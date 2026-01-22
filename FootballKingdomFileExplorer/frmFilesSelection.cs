using System;
using System.IO;
using System.Windows.Forms;

namespace FootballKingdomFileExplorer
{
    public partial class frmFilesSelection : Form
    {
        public frmFilesSelection()
        {
            InitializeComponent();

            this.Load += frmFilesSelection_Load;

            btnGameTbl.Click += btnGameTbl_Click;
            btnGameBin.Click += btnGameBin_Click;
            bnBgmDat.Click += bnBgmDat_Click;
            btnCallDat.Click += btnCallDat_Click;
            btnCommDat.Click += btnCommDat_Click;
            btnSuppDat.Click += btnSuppDat_Click;

            btnApply.Click += btnApply_Click;
            btnClose.Click += btnClose_Click;
        }

        private void frmFilesSelection_Load(object sender, EventArgs e)
        {
            FilesSelectionSettings s = FilesSelectionSettings.Load();

            txtGameTbl.Text = s.GameTblPath;
            txtGameBin.Text = s.GameBinPath;
            txtBgmDat.Text = s.BgmDatPath;
            txtCallDat.Text = s.CallDatPath;
            txtCommDat.Text = s.CommDatPath;
            txtSuppDat.Text = s.SuppDatPath;
        }
        private void btnGameTbl_Click(object sender, EventArgs e)
        {
            BrowseFileIntoTextBox(txtGameTbl, "Select GAME.TBL", "GAME.TBL|GAME.TBL|All files|*.*");
        }

        private void btnGameBin_Click(object sender, EventArgs e)
        {
            BrowseFileIntoTextBox(txtGameBin, "Select GAME.BIN", "GAME.BIN|GAME.BIN|All files|*.*");
        }

        private void bnBgmDat_Click(object sender, EventArgs e)
        {
            BrowseFileIntoTextBox(txtBgmDat, "Select BGM_NPS.DAT", "BGM_NPS.DAT|BGM_NPS.DAT|All files|*.*");
        }

        private void btnCallDat_Click(object sender, EventArgs e)
        {
            BrowseFileIntoTextBox(txtCallDat, "Select CALL_NPS.DAT", "CALL_NPS.DAT|CALL_NPS.DAT|All files|*.*");
        }

        private void btnCommDat_Click(object sender, EventArgs e)
        {
            BrowseFileIntoTextBox(txtCommDat, "Select COMM_NPS.DAT", "COMM_NPS.DAT|COMM_NPS.DAT|All files|*.*");
        }

        private void btnSuppDat_Click(object sender, EventArgs e)
        {
            BrowseFileIntoTextBox(txtSuppDat, "Select SUPP_NPS.DAT", "SUPP_NPS.DAT|SUPP_NPS.DAT|All files|*.*");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            string gameTbl = SafeTrim(txtGameTbl.Text);
            string gameBin = SafeTrim(txtGameBin.Text);

            if (string.IsNullOrEmpty(gameTbl) || !File.Exists(gameTbl))
            {
                MessageBox.Show("GAME.TBL is mandatory to run the application.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(gameBin) || !File.Exists(gameBin))
            {
                MessageBox.Show("GAME.BIN is mandatory to run the application.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateOptionalFile(txtBgmDat, "BGM_NPS.DAT")) return;
            if (!ValidateOptionalFile(txtCallDat, "CALL_NPS.DAT")) return;
            if (!ValidateOptionalFile(txtCommDat, "COMM_NPS.DAT")) return;
            if (!ValidateOptionalFile(txtSuppDat, "SUPP_NPS.DAT")) return;

            FilesSelectionSettings s = new FilesSelectionSettings
            {
                GameTblPath = txtGameTbl.Text.Trim(),
                GameBinPath = txtGameBin.Text.Trim(),
                BgmDatPath = txtBgmDat.Text.Trim(),
                CallDatPath = txtCallDat.Text.Trim(),
                CommDatPath = txtCommDat.Text.Trim(),
                SuppDatPath = txtSuppDat.Text.Trim()
            };

            s.Save();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BrowseFileIntoTextBox(TextBox target, string title, string filter)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Title = title,
                Filter = filter,
                CheckFileExists = true,
                CheckPathExists = true
            };

            string current = SafeTrim(target.Text);
            if (!string.IsNullOrEmpty(current))
            {
                try
                {
                    string dir = Path.GetDirectoryName(current);
                    if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                        ofd.InitialDirectory = dir;

                    string fn = Path.GetFileName(current);
                    if (!string.IsNullOrEmpty(fn))
                        ofd.FileName = fn;
                }
                catch
                {
                    // ignore
                }
            }

            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                target.Text = ofd.FileName;
            }
        }

        private bool ValidateOptionalFile(TextBox tb, string displayName)
        {
            string p = SafeTrim(tb.Text);
            if (string.IsNullOrEmpty(p))
                return true;

            if (!File.Exists(p))
            {
                MessageBox.Show("The path selected for " + displayName + " does not exist.\n\n" + p,
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private string SafeTrim(string s)
        {
            if (s == null) return "";
            return s.Trim();
        }
    }
}
