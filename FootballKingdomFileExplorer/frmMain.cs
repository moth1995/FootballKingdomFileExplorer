using Be.Windows.Forms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
namespace FootballKingdomFileExplorer
{
    public partial class frmMain : Form
    {
        private FileEntry currentFolder;
        private FileEntry rootFolder;
        private ImageList imageListSmall;
        private HexBox hexBox;
        private GameTBL _gameTBL;
        private BinProviderRegistry _bins = new BinProviderRegistry();
        private IBinProvider currentProvider;
        private PictureBox selectedThumb;
        private FileEntry _lastSelectedEntry;
        private const int PAGE_SIZE = 200;
        private int _currentPage = 1;
        private int _prevFolderCurrentPage = 1;
        private int _parentListViewIndex = -1;
        private int _totalPages = 1;

        public frmMain()
        {
            InitializeComponent();
            InitHexViewer();
            if (!EnsureConfiguredOrExit())
                return;
            imageListSmall = new ImageList
            {
                ColorDepth = ColorDepth.Depth32Bit,
                ImageSize = new Size(16, 16)
            };
            LoadIcons();
            lsvMain.SmallImageList = imageListSmall;

            if (!ReloadFromConfig())
            {
                if (!ShowFilesSelectionAndReload())
                {
                    Close();
                    return;
                }
            }
        }
        private bool EnsureConfiguredOrExit()
        {
            FilesSelectionSettings s = FilesSelectionSettings.Load();

            bool ok =
                !string.IsNullOrEmpty(s.GameTblPath) && File.Exists(s.GameTblPath) &&
                !string.IsNullOrEmpty(s.GameBinPath) && File.Exists(s.GameBinPath);

            if (ok)
                return true;

            using (frmFilesSelection f = new frmFilesSelection())
            {
                if (f.ShowDialog(this) != DialogResult.OK)
                {
                    Close();
                    return false;
                }
            }

            if (!ReloadFromConfig())
            {
                Close();
                return false;
            }

            return true;
        }


        private void UpdateCurrentFolderToolTip()
        {
            ttCurrentFolder.SetToolTip(lblPath, currentFolder.Name);
        }

        private void UpdatePagerUI(int totalItems)
        {
            _totalPages = (totalItems + PAGE_SIZE - 1) / PAGE_SIZE;
            if (_totalPages < 1) _totalPages = 1;

            if (_currentPage < 1) _currentPage = 1;
            if (_currentPage > _totalPages) _currentPage = _totalPages;

            txtPage.Text = _currentPage.ToString();
            lblPageTotal.Text = "/ " + _totalPages.ToString();

            btnFirst.Enabled = (_currentPage > 1);
            btnPrev.Enabled = (_currentPage > 1);
            btnNext.Enabled = (_currentPage < _totalPages);
            btnLast.Enabled = (_currentPage < _totalPages);
        }
        private void GoToPage(int page)
        {
            if (page < 1) page = 1;
            if (page > _totalPages) page = _totalPages;

            if (page == _currentPage)
                return;

            _currentPage = page;
            LoadListView();
        }
        private void txtPage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.Handled = true;
            e.SuppressKeyPress = true;

            if (!int.TryParse(txtPage.Text.Trim(), out int page))
            {
                txtPage.Text = _currentPage.ToString();
                return;
            }

            GoToPage(page);
        }

        private void InitHexViewer()
        {
            hexBox = new HexBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,

                StringViewVisible = true,
                LineInfoVisible = true,
                VScrollBarVisible = true,
                UseFixedBytesPerLine = true,
                BytesPerLine = 16,
                Font = new Font("Consolas", 9)
            };


            tpHexViewer.Controls.Clear();
            tpHexViewer.Controls.Add(hexBox);
        }
        private void HexLoadFile(byte[] data)
        {
            hexBox.ByteProvider = new DynamicByteProvider(data);
        }
        private void TextLoad(string text)
        {
            rtbTextViewer.Clear();
            rtbTextViewer.Text = text;
        }


        private FileEntry BuildRootFolder()
        {
            FileEntry root = new FileEntry
            {
                Name = "root",
                IsContainer = true,
                Parent = null,
            };

            List<FileEntry> rootChildren = new List<FileEntry>();
            foreach (var provider in _bins.GetAll())
            {
                string key = provider.Key.ToLower();
                string path = provider.Path;
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                {
                    FileEntry entry = new FileEntry()
                    {
                        Name = Path.GetFileName(path),
                        Size = new FileInfo(path).Length,
                        IsContainer = !key.EndsWith(".tbl"),
                        Parent = root,
                    };
                    rootChildren.Add(entry);
                }
            }

            root.Children = rootChildren.ToArray();

            FileEntry FindRoot(string fileName)
            {
                for (int i = 0; i < root.Children.Length; i++)
                {
                    FileEntry e = root.Children[i];
                    if (e != null && e.Name.Equals(fileName, StringComparison.OrdinalIgnoreCase))
                        return e;
                }
                return null;
            }

            FileEntry gameBin = FindRoot("GAME.BIN") ?? throw new Exception("GAME.BIN entry not found in the root folder.");
            IBinProvider gameProvider = _bins.Get("GAME.BIN") ?? throw new Exception("GAME.BIN provider not found.");

            gameBin.Children = _gameTBL.Entries;
            gameBin.FilesCount = _gameTBL.TotalEntries;
            for (int i = 0; i < gameBin.FilesCount; i++)
            {
                gameBin.Children[i].Parent = gameBin;
            }

            FileEntry systemPak = Utils.FindChildByName(gameBin, "system_start_load.pak");
            if (systemPak != null)
            {
                Utils.ReadPakContainer(systemPak, gameProvider.Data);

                FileEntry bgmHeader = Utils.FindChildByName(systemPak, "sound/bgm/bgm_nps_h.bin");
                FileEntry callHeader = Utils.FindChildByName(systemPak, "sound/call/call_nps_h.bin");
                FileEntry commHeader = Utils.FindChildByName(systemPak, "commentary/commentary_nps_h.bin");
                FileEntry suppHeader = Utils.FindChildByName(systemPak, "sound/supporter/supp_nps_h.bin");

                FileEntry bgmBin = FindRoot("BGM_NPS.DAT");
                FileEntry callBin = FindRoot("CALL_NPS.DAT");
                FileEntry commBin = FindRoot("COMM_NPS.DAT");
                FileEntry suppBin = FindRoot("SUPP_NPS.DAT");

                Utils.ReadNPSHeader(bgmHeader, bgmBin, gameProvider.Data, "bgm");
                Utils.ReadNPSHeader(callHeader, callBin, gameProvider.Data, "call");
                Utils.ReadNPSHeader(commHeader, commBin, gameProvider.Data, "comm");
                Utils.ReadNPSHeader(suppHeader, suppBin, gameProvider.Data, "supp");
            }

            return root;
        }
        private void LoadIcons()
        {
            imageListSmall.Images.Add("folder", DefaultIcons.FolderLarge.ToBitmap());
            imageListSmall.Images.Add("file", DefaultIcons.FileLarge.ToBitmap());
            imageListSmall.Images.Add("image", DefaultIcons.ImageLarge.ToBitmap());
            imageListSmall.Images.Add("audio", DefaultIcons.AudioLarge.ToBitmap());
        }

        private void UpdateCurrentProvider(string currentFolder)
        {
            if (currentFolder == null) { return; }

            if (currentFolder == "root")
            {
                currentProvider = null;
                return;
            }

            if (_bins.Get(currentFolder) != null)
            {
                currentProvider = _bins.Get(currentFolder);
            }
        }

        private void LoadListView()
        {
            lsvMain.BeginUpdate();
            try
            {
                lsvMain.Items.Clear();
                lblPath.Text = currentFolder.Name;
                UpdateCurrentProvider(currentFolder.Name);
                UpdateCurrentFolderToolTip();
                pbFolderIcon.Image = DefaultIcons.FolderLarge.ToBitmap();

                FileEntry[] children = currentFolder.Children;

                UpdatePagerUI(children.Length);

                if (currentFolder.Parent != null)
                {
                    ListViewItem upItem = new ListViewItem("..");
                    upItem.SubItems.Add("");
                    upItem.ImageKey = "folder";
                    upItem.Tag = "UP";
                    lsvMain.Items.Add(upItem);
                }

                int start = (_currentPage - 1) * PAGE_SIZE;
                int end = start + PAGE_SIZE;
                if (end > children.Length) end = children.Length;

                for (int i = start; i < end; i++)
                {
                    FileEntry entry = children[i];
                    if (entry == null) continue;

                    ListViewItem item = new ListViewItem(entry.Name);
                    item.SubItems.Add(entry.Size.ToString());
                    item.SubItems.Add(entry.Offset.ToString());
                    item.Tag = entry;

                    if (entry.IsContainer)
                        item.ImageKey = "folder";
                    else if (Utils.IsImageFile(entry.Name))
                        item.ImageKey = "image";
                    else if (Utils.IsAudioFile(entry.Name))
                        item.ImageKey = "audio";
                    else
                        item.ImageKey = "file";

                    lsvMain.Items.Add(item);
                }
            }
            finally
            {
                lsvMain.EndUpdate();
            }
        }

        private void btnFirst_Click(object sender, EventArgs e) { GoToPage(1); }
        private void btnPrev_Click(object sender, EventArgs e) { GoToPage(_currentPage - 1); }
        private void btnNext_Click(object sender, EventArgs e) { GoToPage(_currentPage + 1); }
        private void btnLast_Click(object sender, EventArgs e) { GoToPage(_totalPages); }

        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            NavigateIntoSelectedItem();
        }

        private void exportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (lsvMain.SelectedItems.Count == 0)
                return;

            ListViewItem it = lsvMain.SelectedItems[0];
            if (!(it.Tag is FileEntry fe) || fe.Size <= 0)
                return;
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    string exportPath = Path.Combine(fbd.SelectedPath, Utils.GetFileNameOnly(fe.Name));
                    Utils.ExtractEntry(fe, exportPath, currentProvider.Data);
                    MessageBox.Show($"File exported to: {exportPath}", "Export File", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void importToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!(lsvMain.SelectedItems[0].Tag is FileEntry fe))
                return;

            OpenFileDialog ofd = new OpenFileDialog
            {
                Title = "Import File",
                FileName = fe.Name
            };

            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                Utils.ImportEntry(fe, ofd.FileName, currentProvider.Data);
                MessageBox.Show($"The file {ofd.FileName} was imported correctly");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error when importing", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowListViewContextMenu(object sender, MouseEventArgs e)
        {
            ListViewHitTestInfo hit = lsvMain.HitTest(e.Location);

            if (hit.Item == null)
                return;

            if (!(hit.Item.Tag is FileEntry))
                return;

            if (hit.Item.Tag is FileEntry entry && entry.Parent.Parent == null)
                return;

            lsvMain.SelectedItems.Clear();
            hit.Item.Selected = true;
            hit.Item.Focused = true;

            cmsList.Show(lsvMain, e.Location);

        }
        private void LoadRightPanelForEntry(FileEntry fe)
        {
            if (fe == null)
                return;

            if (_lastSelectedEntry == fe)
                return;

            if (fe.Parent != null && fe.Parent.Parent == null)
                return;

            Utils.ReadFileEntry(fe, currentProvider.Data);

            HexLoadFile(fe.Data);
            TextLoad("");
            pbImagePreview.Image = null;
            ClearPreviews();

            if (fe.Name.EndsWith(".lst", StringComparison.OrdinalIgnoreCase))
            {
                string text = Utils.DecryptName(fe.Data, true);
                TextLoad(text);
                tcMain.SelectedTab = tpTextViewer;
            }
            else if (fe.Name.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
            {
                string text = System.Text.Encoding.UTF8.GetString(fe.Data);
                TextLoad(text);
                tcMain.SelectedTab = tpTextViewer;
            }
            else if (Utils.IsImageFile(fe.Name))
            {
                TM2 tim2 = new TM2(fe.Data);
                tcMain.SelectedTab = tpImagePreview;

                for (int i = 0; i < tim2.pictureCount; i++)
                {
                    Bitmap bmp = tim2.DecodeImage(i);
                    AddPreviewImage(bmp, i);
                }
            }
            else
            {
                tcMain.SelectedTab = tpHexViewer;
            }

            _lastSelectedEntry = fe;
        }

        private void AddPreviewImage(Bitmap bmp, int index)
        {
            Panel container = new Panel
            {
                Width = 160,
                Height = 145,
                Margin = new Padding(4)
            };

            PictureBox pb = new PictureBox
            {
                Width = 160,
                Height = 120,
                Top = 0,
                Left = 0,
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = bmp,
                Cursor = Cursors.Hand,
                Tag = bmp,
                BorderStyle = BorderStyle.FixedSingle
            };

            pb.Click += Thumbnail_Click;

            Label lbl = new Label
            {
                Text = $"{index}. {bmp.Width}x{bmp.Height}",
                Width = 160,
                Height = 20,
                Top = 120,
                Left = 0,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 8f),

                Cursor = Cursors.Hand,
                Tag = pb
            };
            lbl.Click += Thumbnail_Click;

            container.Controls.Add(pb);
            container.Controls.Add(lbl);

            flowImages.Controls.Add(container);
        }


        private void Thumbnail_Click(object sender, EventArgs e)
        {
            if (!(sender is PictureBox thumb))
                return;

            if (!(thumb.Tag is Bitmap bmp))
                return;

            if (thumb == selectedThumb)
                return;

            if (selectedThumb != null)
                selectedThumb.BackColor = SystemColors.Control;

            selectedThumb = thumb;
            selectedThumb.BackColor = Color.DodgerBlue;

            pbImagePreview.Image?.Dispose();

            pbImagePreview.Image = (Bitmap)bmp.Clone();
        }

        private void ClearPreviews()
        {
            foreach (Control c in flowImages.Controls)
            {
                if (c is PictureBox pb && pb.Image != null)
                    pb.Image.Dispose();
                c.Dispose();
            }
            flowImages.Controls.Clear();
        }
        private void listView1_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                ShowListViewContextMenu(sender, e);
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string message = @"Football Kingdom File Explorer
Version 1.0

Features:
- View and manage most Football Kingdom related files.
- Export and import individual files.
- Hex viewer and text viewer for file contents.
- Image preview for supported formats.


Developed by PES Indie Team AKA marqisspes6 on evoweb :)";
            MessageBox.Show(message, "About Football Kingdom File Explorer", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void helpToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            string message = @"Football Kingdom File Explorer Help

- To navigate through the file structure, double-click on folders to open them and use the '..' entry to go back.
- Use the context menu (right-click) on files to export or import them.
- The hex viewer displays the raw bytes of the selected file.
- The text viewer shows decrypted text files.
- The image preview tab displays images contained in .nut files.

For further assistance, feel free to ask at evoweb forum.
";
            MessageBox.Show(message, "Football Kingdom File Explorer Help", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void checkForUpdatesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Version current = new Version(Application.ProductVersion);
            try
            {
                var r = GitHubUpdateChecker.CheckLatestRelease(
                    "moth1995",
                    "FootballKingdomFileExplorer",
                    current);

                if (r.HasUpdate)
                {
                    DialogResult res = MessageBox.Show("New version available: " + r.LatestVersion + "\n" + r.ReleaseUrl, "New update available", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (res == DialogResult.Yes) 
                    {
                        System.Diagnostics.Process.Start(r.ReleaseUrl);
                    }
                }
                else
                {
                    MessageBox.Show("You're already using the latest version: " + r.LatestVersion, "Football Kingdom File Explorer", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while looking for updates:\n\n" + ex.Message, "Football Kingdom File Explorer Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void allToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (var provider in _bins.GetAll())
                {
                    File.WriteAllBytes(provider.Path, currentProvider.Data);

                }
                MessageBox.Show($"All files saved.", "Export All", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while exporting the files. Error {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveFileAs(object sender, EventArgs e)
        {
            if (!(sender is ToolStripMenuItem menuItem))
                return;

            string fileName = menuItem.Text;

            using (var fd = new SaveFileDialog())
            {
                fd.Title = $"Save {fileName} As";
                fd.FileName = fileName;
                fd.Filter = "BIN Files (*.bin)|*.bin|All Files (*.*)|*.*";
                if (fd.ShowDialog() != DialogResult.OK)
                    return;
                try
                {
                    File.WriteAllBytes(fd.FileName, _bins.Get(fileName).Data);
                    MessageBox.Show($"{fileName} file saved successfully.", $"Save {fileName}", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred while saving the {fileName} file. Error {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SaveFile(object sender, EventArgs e)
        {
            if (!(sender is ToolStripMenuItem menuItem))
                return;

            string fileName = menuItem.Text;
            try
            {
                IBinProvider provider = _bins.Get(fileName);
                File.WriteAllBytes(provider.Path, provider.Data);
                MessageBox.Show($"{fileName} file saved successfully.", $"Save {fileName}", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while saving the {fileName} file. Error {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ShowFilesSelectionAndReload())
                return;
        }
        private bool ShowFilesSelectionAndReload()
        {
            using (frmFilesSelection f = new frmFilesSelection())
            {
                if (f.ShowDialog(this) != DialogResult.OK)
                    return false;
            }
            return ReloadFromConfig();
        }
        private bool ReloadFromConfig()
        {
            try
            {
                FilesSelectionSettings s = FilesSelectionSettings.Load();

                if (string.IsNullOrEmpty(s.GameTblPath) || !File.Exists(s.GameTblPath))
                    return false;

                if (string.IsNullOrEmpty(s.GameBinPath) || !File.Exists(s.GameBinPath))
                    return false;

                _bins = new BinProviderRegistry();
                currentProvider = null;

                _gameTBL = Utils.ReadGameTBL(s.GameTblPath);

                AddProviderIfExists("GAME.BIN", s.GameBinPath);
                AddProviderIfExists("GAME.TBL", s.GameTblPath);
                AddProviderIfExists("BGM_NPS.DAT", s.BgmDatPath);
                AddProviderIfExists("CALL_NPS.DAT", s.CallDatPath);
                AddProviderIfExists("COMM_NPS.DAT", s.CommDatPath);
                AddProviderIfExists("SUPP_NPS.DAT", s.SuppDatPath);

                rootFolder = BuildRootFolder();
                currentFolder = rootFolder;

                _currentPage = 1;
                _prevFolderCurrentPage = 1;
                _lastSelectedEntry = null;

                HexLoadFile(new byte[0]);
                TextLoad("");
                pbImagePreview.Image = null;
                ClearPreviews();

                LoadListView();
                UpdateCurrentFolderToolTip();

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading files from configuration:\n\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void AddProviderIfExists(string key, string path)
        {
            if (string.IsNullOrEmpty(path))
                return;

            if (!File.Exists(path))
                return;

            _bins.Add(new BinProvider(key, path));
        }

        private void lsvMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvMain.SelectedItems.Count == 0)
                return;

            ListViewItem it = lsvMain.SelectedItems[0];

            if (it.Tag is string v && v == "UP")
                return;

            if (!(it.Tag is FileEntry fe))
                return;

            LoadRightPanelForEntry(fe);
        }
        private void NavigateIntoSelectedItem()
        {
            if (lsvMain.SelectedItems.Count == 0)
                return;

            ListViewItem selectedItem = lsvMain.SelectedItems[0];

            if (selectedItem.Tag is string && selectedItem.Tag.ToString() == "UP")
            {
                currentFolder = currentFolder.Parent;
                UpdateCurrentFolderToolTip();
                _currentPage = _prevFolderCurrentPage;
                LoadListView();
                if (_parentListViewIndex >= 0 && _parentListViewIndex < lsvMain.Items.Count)
                {
                    lsvMain.SelectedItems.Clear();
                    ListViewItem it = lsvMain.Items[_parentListViewIndex];
                    it.Selected = true;
                    it.Focused = true;
                    it.EnsureVisible();
                    lsvMain.Focus();
                }
                return;
            }

            if (!(selectedItem.Tag is FileEntry entry))
                return;

            if (!entry.IsContainer)
                return;

            if (entry.Children == null)
            {
                if (entry.Name.EndsWith(".std", StringComparison.OrdinalIgnoreCase))
                {
                    Utils.ReadStdEntry(entry, currentProvider.Data);
                }
                else if (entry.Name.EndsWith(".num", StringComparison.OrdinalIgnoreCase))
                {
                    Utils.ReadNumEntry(entry, currentProvider.Data);
                }
                else if (entry.Name.EndsWith(".fhm", StringComparison.OrdinalIgnoreCase))
                {
                    Utils.ReadNumEntry(entry, currentProvider.Data);
                }
                else if (entry.Name.EndsWith(".fmd", StringComparison.OrdinalIgnoreCase))
                {
                    Utils.ReadNumEntry(entry, currentProvider.Data);
                }
                else if (entry.Name.EndsWith(".pak", StringComparison.OrdinalIgnoreCase) && entry.FilesCount > 1)
                {
                    Utils.ReadPakContainer(entry, currentProvider.Data);
                }
                else if (entry.Name.EndsWith(".pak", StringComparison.OrdinalIgnoreCase))
                {
                    Utils.ReadPakEntry(entry, currentProvider.Data);
                }
                else
                {
                    throw new InvalidDataException("Unknown container type.");
                }
            }

            currentFolder = entry;
            UpdateCurrentFolderToolTip();
            _prevFolderCurrentPage = _currentPage;
            _parentListViewIndex = (lsvMain.SelectedIndices.Count > 0) ? lsvMain.SelectedIndices[0] : -1;
            _currentPage = 1;
            LoadListView();
        }

        private void lsvMain_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                NavigateIntoSelectedItem();
                return;
            }

            if (e.KeyCode == Keys.Back)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;

                if (currentFolder != null && currentFolder.Parent != null)
                {
                    currentFolder = currentFolder.Parent;
                    UpdateCurrentFolderToolTip();
                    _currentPage = _prevFolderCurrentPage;
                    LoadListView();
                }
                return;
            }
        }

        private void decryptTextToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (lsvMain.SelectedItems.Count == 0)
                return;

            ListViewItem it = lsvMain.SelectedItems[0];

            if (it.Tag is string v && v == "UP")
                return;

            if (!(it.Tag is FileEntry fe))
                return;

            try
            {
                string text = Utils.DecryptName(fe.Data, true);
                TextLoad(text);
                tcMain.SelectedTab = tpTextViewer;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while decrypting the text. Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
