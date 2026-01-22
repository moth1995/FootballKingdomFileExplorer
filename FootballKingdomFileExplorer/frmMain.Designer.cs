namespace FootballKingdomFileExplorer
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.msMain = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gAMEBINToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bGMNPSDATToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cALLNPSDATToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cOMMNPSDATToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sUPPNPSDATToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.allToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gAMEBINToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.bGMNPSDATToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.cALLNPSDATToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.cOMMNPSDATToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.sUPPNPSDATToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportSelectionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.importAllToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportAllToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.importAllToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.checkForUpdatesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.scMain = new System.Windows.Forms.SplitContainer();
            this.lsvMain = new System.Windows.Forms.ListView();
            this.chName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chSize = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chOffset = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblPath = new System.Windows.Forms.Label();
            this.pbFolderIcon = new System.Windows.Forms.PictureBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblPageTotal = new System.Windows.Forms.Label();
            this.txtPage = new System.Windows.Forms.TextBox();
            this.btnLast = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnPrev = new System.Windows.Forms.Button();
            this.btnFirst = new System.Windows.Forms.Button();
            this.tcMain = new System.Windows.Forms.TabControl();
            this.tpHexViewer = new System.Windows.Forms.TabPage();
            this.tpTextViewer = new System.Windows.Forms.TabPage();
            this.rtbTextViewer = new System.Windows.Forms.RichTextBox();
            this.tpImagePreview = new System.Windows.Forms.TabPage();
            this.scImageViewer = new System.Windows.Forms.SplitContainer();
            this.pbImagePreview = new System.Windows.Forms.PictureBox();
            this.flowImages = new System.Windows.Forms.FlowLayoutPanel();
            this.cmsList = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.exportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.importToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ttCurrentFolder = new System.Windows.Forms.ToolTip(this.components);
            this.decryptTextToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.msMain.SuspendLayout();
            this.scMain.Panel1.SuspendLayout();
            this.scMain.Panel2.SuspendLayout();
            this.scMain.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbFolderIcon)).BeginInit();
            this.panel2.SuspendLayout();
            this.tcMain.SuspendLayout();
            this.tpTextViewer.SuspendLayout();
            this.tpImagePreview.SuspendLayout();
            this.scImageViewer.Panel1.SuspendLayout();
            this.scImageViewer.Panel2.SuspendLayout();
            this.scImageViewer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbImagePreview)).BeginInit();
            this.cmsList.SuspendLayout();
            this.SuspendLayout();
            // 
            // msMain
            // 
            this.msMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.editToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.msMain.Location = new System.Drawing.Point(0, 0);
            this.msMain.Name = "msMain";
            this.msMain.Size = new System.Drawing.Size(954, 24);
            this.msMain.TabIndex = 0;
            this.msMain.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.saveAsToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.openToolStripMenuItem.Text = "Open";
            this.openToolStripMenuItem.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.gAMEBINToolStripMenuItem,
            this.bGMNPSDATToolStripMenuItem,
            this.cALLNPSDATToolStripMenuItem,
            this.cOMMNPSDATToolStripMenuItem,
            this.sUPPNPSDATToolStripMenuItem,
            this.allToolStripMenuItem});
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(121, 22);
            this.saveToolStripMenuItem.Text = "Save";
            // 
            // gAMEBINToolStripMenuItem
            // 
            this.gAMEBINToolStripMenuItem.Name = "gAMEBINToolStripMenuItem";
            this.gAMEBINToolStripMenuItem.Size = new System.Drawing.Size(164, 22);
            this.gAMEBINToolStripMenuItem.Text = "GAME.BIN";
            this.gAMEBINToolStripMenuItem.Click += new System.EventHandler(this.SaveFile);
            // 
            // bGMNPSDATToolStripMenuItem
            // 
            this.bGMNPSDATToolStripMenuItem.Name = "bGMNPSDATToolStripMenuItem";
            this.bGMNPSDATToolStripMenuItem.Size = new System.Drawing.Size(164, 22);
            this.bGMNPSDATToolStripMenuItem.Text = "BGM_NPS.DAT";
            this.bGMNPSDATToolStripMenuItem.Click += new System.EventHandler(this.SaveFile);
            // 
            // cALLNPSDATToolStripMenuItem
            // 
            this.cALLNPSDATToolStripMenuItem.Name = "cALLNPSDATToolStripMenuItem";
            this.cALLNPSDATToolStripMenuItem.Size = new System.Drawing.Size(164, 22);
            this.cALLNPSDATToolStripMenuItem.Text = "CALL_NPS.DAT";
            this.cALLNPSDATToolStripMenuItem.Click += new System.EventHandler(this.SaveFile);
            // 
            // cOMMNPSDATToolStripMenuItem
            // 
            this.cOMMNPSDATToolStripMenuItem.Name = "cOMMNPSDATToolStripMenuItem";
            this.cOMMNPSDATToolStripMenuItem.Size = new System.Drawing.Size(164, 22);
            this.cOMMNPSDATToolStripMenuItem.Text = "COMM_NPS.DAT";
            this.cOMMNPSDATToolStripMenuItem.Click += new System.EventHandler(this.SaveFile);
            // 
            // sUPPNPSDATToolStripMenuItem
            // 
            this.sUPPNPSDATToolStripMenuItem.Name = "sUPPNPSDATToolStripMenuItem";
            this.sUPPNPSDATToolStripMenuItem.Size = new System.Drawing.Size(164, 22);
            this.sUPPNPSDATToolStripMenuItem.Text = "SUPP_NPS.DAT";
            this.sUPPNPSDATToolStripMenuItem.Click += new System.EventHandler(this.SaveFile);
            // 
            // allToolStripMenuItem
            // 
            this.allToolStripMenuItem.Name = "allToolStripMenuItem";
            this.allToolStripMenuItem.Size = new System.Drawing.Size(164, 22);
            this.allToolStripMenuItem.Text = "All";
            this.allToolStripMenuItem.Click += new System.EventHandler(this.allToolStripMenuItem_Click);
            // 
            // saveAsToolStripMenuItem
            // 
            this.saveAsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.gAMEBINToolStripMenuItem1,
            this.bGMNPSDATToolStripMenuItem1,
            this.cALLNPSDATToolStripMenuItem1,
            this.cOMMNPSDATToolStripMenuItem1,
            this.sUPPNPSDATToolStripMenuItem1});
            this.saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            this.saveAsToolStripMenuItem.Size = new System.Drawing.Size(121, 22);
            this.saveAsToolStripMenuItem.Text = "Save as...";
            // 
            // gAMEBINToolStripMenuItem1
            // 
            this.gAMEBINToolStripMenuItem1.Name = "gAMEBINToolStripMenuItem1";
            this.gAMEBINToolStripMenuItem1.Size = new System.Drawing.Size(164, 22);
            this.gAMEBINToolStripMenuItem1.Text = "GAME.BIN";
            this.gAMEBINToolStripMenuItem1.Click += new System.EventHandler(this.SaveFileAs);
            // 
            // bGMNPSDATToolStripMenuItem1
            // 
            this.bGMNPSDATToolStripMenuItem1.Name = "bGMNPSDATToolStripMenuItem1";
            this.bGMNPSDATToolStripMenuItem1.Size = new System.Drawing.Size(164, 22);
            this.bGMNPSDATToolStripMenuItem1.Text = "BGM_NPS.DAT";
            this.bGMNPSDATToolStripMenuItem1.Click += new System.EventHandler(this.SaveFileAs);
            // 
            // cALLNPSDATToolStripMenuItem1
            // 
            this.cALLNPSDATToolStripMenuItem1.Name = "cALLNPSDATToolStripMenuItem1";
            this.cALLNPSDATToolStripMenuItem1.Size = new System.Drawing.Size(164, 22);
            this.cALLNPSDATToolStripMenuItem1.Text = "CALL_NPS.DAT";
            this.cALLNPSDATToolStripMenuItem1.Click += new System.EventHandler(this.SaveFileAs);
            // 
            // cOMMNPSDATToolStripMenuItem1
            // 
            this.cOMMNPSDATToolStripMenuItem1.Name = "cOMMNPSDATToolStripMenuItem1";
            this.cOMMNPSDATToolStripMenuItem1.Size = new System.Drawing.Size(164, 22);
            this.cOMMNPSDATToolStripMenuItem1.Text = "COMM_NPS.DAT";
            this.cOMMNPSDATToolStripMenuItem1.Click += new System.EventHandler(this.SaveFileAs);
            // 
            // sUPPNPSDATToolStripMenuItem1
            // 
            this.sUPPNPSDATToolStripMenuItem1.Name = "sUPPNPSDATToolStripMenuItem1";
            this.sUPPNPSDATToolStripMenuItem1.Size = new System.Drawing.Size(164, 22);
            this.sUPPNPSDATToolStripMenuItem1.Text = "SUPP_NPS.DAT";
            this.sUPPNPSDATToolStripMenuItem1.Click += new System.EventHandler(this.SaveFileAs);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(121, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exportSelectionToolStripMenuItem,
            this.importAllToolStripMenuItem,
            this.exportAllToolStripMenuItem,
            this.importAllToolStripMenuItem1});
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(39, 20);
            this.editToolStripMenuItem.Text = "Edit";
            // 
            // exportSelectionToolStripMenuItem
            // 
            this.exportSelectionToolStripMenuItem.Name = "exportSelectionToolStripMenuItem";
            this.exportSelectionToolStripMenuItem.Size = new System.Drawing.Size(165, 22);
            this.exportSelectionToolStripMenuItem.Text = "Export select files";
            // 
            // importAllToolStripMenuItem
            // 
            this.importAllToolStripMenuItem.Name = "importAllToolStripMenuItem";
            this.importAllToolStripMenuItem.Size = new System.Drawing.Size(165, 22);
            this.importAllToolStripMenuItem.Text = "Import files";
            // 
            // exportAllToolStripMenuItem
            // 
            this.exportAllToolStripMenuItem.Name = "exportAllToolStripMenuItem";
            this.exportAllToolStripMenuItem.Size = new System.Drawing.Size(165, 22);
            this.exportAllToolStripMenuItem.Text = "Export all";
            // 
            // importAllToolStripMenuItem1
            // 
            this.importAllToolStripMenuItem1.Name = "importAllToolStripMenuItem1";
            this.importAllToolStripMenuItem1.Size = new System.Drawing.Size(165, 22);
            this.importAllToolStripMenuItem1.Text = "Import all";
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.helpToolStripMenuItem1,
            this.checkForUpdatesToolStripMenuItem,
            this.aboutToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // helpToolStripMenuItem1
            // 
            this.helpToolStripMenuItem1.Name = "helpToolStripMenuItem1";
            this.helpToolStripMenuItem1.Size = new System.Drawing.Size(170, 22);
            this.helpToolStripMenuItem1.Text = "Help";
            this.helpToolStripMenuItem1.Click += new System.EventHandler(this.helpToolStripMenuItem1_Click);
            // 
            // checkForUpdatesToolStripMenuItem
            // 
            this.checkForUpdatesToolStripMenuItem.Name = "checkForUpdatesToolStripMenuItem";
            this.checkForUpdatesToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this.checkForUpdatesToolStripMenuItem.Text = "Check for updates";
            this.checkForUpdatesToolStripMenuItem.Click += new System.EventHandler(this.checkForUpdatesToolStripMenuItem_Click);
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            // 
            // scMain
            // 
            this.scMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.scMain.Location = new System.Drawing.Point(0, 24);
            this.scMain.Name = "scMain";
            // 
            // scMain.Panel1
            // 
            this.scMain.Panel1.Controls.Add(this.lsvMain);
            this.scMain.Panel1.Controls.Add(this.tableLayoutPanel1);
            // 
            // scMain.Panel2
            // 
            this.scMain.Panel2.Controls.Add(this.tcMain);
            this.scMain.Size = new System.Drawing.Size(954, 554);
            this.scMain.SplitterDistance = 374;
            this.scMain.SplitterWidth = 10;
            this.scMain.TabIndex = 1;
            // 
            // lsvMain
            // 
            this.lsvMain.CheckBoxes = true;
            this.lsvMain.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.chName,
            this.chSize,
            this.chOffset});
            this.lsvMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsvMain.FullRowSelect = true;
            this.lsvMain.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lsvMain.HideSelection = false;
            this.lsvMain.Location = new System.Drawing.Point(0, 27);
            this.lsvMain.MultiSelect = false;
            this.lsvMain.Name = "lsvMain";
            this.lsvMain.Size = new System.Drawing.Size(374, 527);
            this.lsvMain.TabIndex = 0;
            this.lsvMain.UseCompatibleStateImageBehavior = false;
            this.lsvMain.View = System.Windows.Forms.View.Details;
            this.lsvMain.SelectedIndexChanged += new System.EventHandler(this.lsvMain_SelectedIndexChanged);
            this.lsvMain.DoubleClick += new System.EventHandler(this.listView1_DoubleClick);
            this.lsvMain.KeyDown += new System.Windows.Forms.KeyEventHandler(this.lsvMain_KeyDown);
            this.lsvMain.MouseClick += new System.Windows.Forms.MouseEventHandler(this.listView1_MouseClick);
            // 
            // chName
            // 
            this.chName.Text = "Name";
            this.chName.Width = 225;
            // 
            // chSize
            // 
            this.chSize.Text = "Size";
            this.chSize.Width = 59;
            // 
            // chOffset
            // 
            this.chOffset.Text = "Offset";
            this.chOffset.Width = 67;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panel2, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(374, 27);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblPath);
            this.panel1.Controls.Add(this.pbFolderIcon);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(130, 27);
            this.panel1.TabIndex = 0;
            // 
            // lblPath
            // 
            this.lblPath.AutoSize = true;
            this.lblPath.Location = new System.Drawing.Point(39, 7);
            this.lblPath.Name = "lblPath";
            this.lblPath.Size = new System.Drawing.Size(69, 13);
            this.lblPath.TabIndex = 1;
            this.lblPath.Text = "current folder";
            // 
            // pbFolderIcon
            // 
            this.pbFolderIcon.Location = new System.Drawing.Point(3, 0);
            this.pbFolderIcon.Name = "pbFolderIcon";
            this.pbFolderIcon.Size = new System.Drawing.Size(32, 27);
            this.pbFolderIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbFolderIcon.TabIndex = 0;
            this.pbFolderIcon.TabStop = false;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.lblPageTotal);
            this.panel2.Controls.Add(this.txtPage);
            this.panel2.Controls.Add(this.btnLast);
            this.panel2.Controls.Add(this.btnNext);
            this.panel2.Controls.Add(this.btnPrev);
            this.panel2.Controls.Add(this.btnFirst);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(130, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(244, 27);
            this.panel2.TabIndex = 1;
            // 
            // lblPageTotal
            // 
            this.lblPageTotal.AutoSize = true;
            this.lblPageTotal.Location = new System.Drawing.Point(127, 8);
            this.lblPageTotal.Name = "lblPageTotal";
            this.lblPageTotal.Size = new System.Drawing.Size(24, 13);
            this.lblPageTotal.TabIndex = 5;
            this.lblPageTotal.Text = "/99";
            // 
            // txtPage
            // 
            this.txtPage.Location = new System.Drawing.Point(93, 4);
            this.txtPage.Name = "txtPage";
            this.txtPage.Size = new System.Drawing.Size(29, 20);
            this.txtPage.TabIndex = 4;
            this.txtPage.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPage_KeyDown);
            // 
            // btnLast
            // 
            this.btnLast.Location = new System.Drawing.Point(191, 3);
            this.btnLast.Name = "btnLast";
            this.btnLast.Size = new System.Drawing.Size(31, 23);
            this.btnLast.TabIndex = 3;
            this.btnLast.Text = ">>";
            this.btnLast.UseVisualStyleBackColor = true;
            this.btnLast.Click += new System.EventHandler(this.btnLast_Click);
            // 
            // btnNext
            // 
            this.btnNext.Location = new System.Drawing.Point(154, 3);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(31, 23);
            this.btnNext.TabIndex = 2;
            this.btnNext.Text = ">";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnPrev
            // 
            this.btnPrev.Location = new System.Drawing.Point(54, 3);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(31, 23);
            this.btnPrev.TabIndex = 1;
            this.btnPrev.Text = "<";
            this.btnPrev.UseVisualStyleBackColor = true;
            this.btnPrev.Click += new System.EventHandler(this.btnPrev_Click);
            // 
            // btnFirst
            // 
            this.btnFirst.Location = new System.Drawing.Point(17, 3);
            this.btnFirst.Name = "btnFirst";
            this.btnFirst.Size = new System.Drawing.Size(31, 23);
            this.btnFirst.TabIndex = 0;
            this.btnFirst.Text = "<<";
            this.btnFirst.UseVisualStyleBackColor = true;
            this.btnFirst.Click += new System.EventHandler(this.btnFirst_Click);
            // 
            // tcMain
            // 
            this.tcMain.Controls.Add(this.tpHexViewer);
            this.tcMain.Controls.Add(this.tpTextViewer);
            this.tcMain.Controls.Add(this.tpImagePreview);
            this.tcMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tcMain.Location = new System.Drawing.Point(0, 0);
            this.tcMain.Name = "tcMain";
            this.tcMain.SelectedIndex = 0;
            this.tcMain.Size = new System.Drawing.Size(570, 554);
            this.tcMain.TabIndex = 0;
            // 
            // tpHexViewer
            // 
            this.tpHexViewer.Location = new System.Drawing.Point(4, 22);
            this.tpHexViewer.Name = "tpHexViewer";
            this.tpHexViewer.Padding = new System.Windows.Forms.Padding(3);
            this.tpHexViewer.Size = new System.Drawing.Size(562, 528);
            this.tpHexViewer.TabIndex = 0;
            this.tpHexViewer.Text = "Hex";
            this.tpHexViewer.UseVisualStyleBackColor = true;
            // 
            // tpTextViewer
            // 
            this.tpTextViewer.Controls.Add(this.rtbTextViewer);
            this.tpTextViewer.Location = new System.Drawing.Point(4, 22);
            this.tpTextViewer.Name = "tpTextViewer";
            this.tpTextViewer.Padding = new System.Windows.Forms.Padding(3);
            this.tpTextViewer.Size = new System.Drawing.Size(562, 528);
            this.tpTextViewer.TabIndex = 1;
            this.tpTextViewer.Text = "Text";
            this.tpTextViewer.UseVisualStyleBackColor = true;
            // 
            // rtbTextViewer
            // 
            this.rtbTextViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbTextViewer.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbTextViewer.Location = new System.Drawing.Point(3, 3);
            this.rtbTextViewer.Name = "rtbTextViewer";
            this.rtbTextViewer.ReadOnly = true;
            this.rtbTextViewer.Size = new System.Drawing.Size(556, 522);
            this.rtbTextViewer.TabIndex = 0;
            this.rtbTextViewer.Text = "";
            this.rtbTextViewer.WordWrap = false;
            // 
            // tpImagePreview
            // 
            this.tpImagePreview.Controls.Add(this.scImageViewer);
            this.tpImagePreview.Location = new System.Drawing.Point(4, 22);
            this.tpImagePreview.Name = "tpImagePreview";
            this.tpImagePreview.Size = new System.Drawing.Size(562, 528);
            this.tpImagePreview.TabIndex = 2;
            this.tpImagePreview.Text = "Image";
            this.tpImagePreview.UseVisualStyleBackColor = true;
            // 
            // scImageViewer
            // 
            this.scImageViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.scImageViewer.Location = new System.Drawing.Point(0, 0);
            this.scImageViewer.Name = "scImageViewer";
            this.scImageViewer.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // scImageViewer.Panel1
            // 
            this.scImageViewer.Panel1.Controls.Add(this.pbImagePreview);
            // 
            // scImageViewer.Panel2
            // 
            this.scImageViewer.Panel2.Controls.Add(this.flowImages);
            this.scImageViewer.Size = new System.Drawing.Size(562, 528);
            this.scImageViewer.SplitterDistance = 351;
            this.scImageViewer.SplitterWidth = 10;
            this.scImageViewer.TabIndex = 1;
            // 
            // pbImagePreview
            // 
            this.pbImagePreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbImagePreview.Location = new System.Drawing.Point(0, 0);
            this.pbImagePreview.Name = "pbImagePreview";
            this.pbImagePreview.Padding = new System.Windows.Forms.Padding(60, 20, 60, 20);
            this.pbImagePreview.Size = new System.Drawing.Size(562, 351);
            this.pbImagePreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbImagePreview.TabIndex = 0;
            this.pbImagePreview.TabStop = false;
            // 
            // flowImages
            // 
            this.flowImages.AutoScroll = true;
            this.flowImages.AutoSize = true;
            this.flowImages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowImages.Location = new System.Drawing.Point(0, 0);
            this.flowImages.Margin = new System.Windows.Forms.Padding(0);
            this.flowImages.Name = "flowImages";
            this.flowImages.Padding = new System.Windows.Forms.Padding(4);
            this.flowImages.Size = new System.Drawing.Size(562, 167);
            this.flowImages.TabIndex = 0;
            this.flowImages.WrapContents = false;
            // 
            // cmsList
            // 
            this.cmsList.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exportToolStripMenuItem,
            this.importToolStripMenuItem,
            this.decryptTextToolStripMenuItem});
            this.cmsList.Name = "cmsList";
            this.cmsList.Size = new System.Drawing.Size(181, 92);
            // 
            // exportToolStripMenuItem
            // 
            this.exportToolStripMenuItem.Name = "exportToolStripMenuItem";
            this.exportToolStripMenuItem.Size = new System.Drawing.Size(110, 22);
            this.exportToolStripMenuItem.Text = "Export";
            this.exportToolStripMenuItem.Click += new System.EventHandler(this.exportToolStripMenuItem_Click);
            // 
            // importToolStripMenuItem
            // 
            this.importToolStripMenuItem.Name = "importToolStripMenuItem";
            this.importToolStripMenuItem.Size = new System.Drawing.Size(110, 22);
            this.importToolStripMenuItem.Text = "Import";
            this.importToolStripMenuItem.Click += new System.EventHandler(this.importToolStripMenuItem_Click);
            // 
            // decryptTextToolStripMenuItem
            // 
            this.decryptTextToolStripMenuItem.Name = "decryptTextToolStripMenuItem";
            this.decryptTextToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.decryptTextToolStripMenuItem.Text = "Decrypt text";
            this.decryptTextToolStripMenuItem.Click += new System.EventHandler(this.decryptTextToolStripMenuItem_Click);
            // 
            // frmFKM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(954, 578);
            this.Controls.Add(this.scMain);
            this.Controls.Add(this.msMain);
            this.MainMenuStrip = this.msMain;
            this.MinimumSize = new System.Drawing.Size(816, 489);
            this.Name = "frmFKM";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Football Kingdom File Explorer";
            this.msMain.ResumeLayout(false);
            this.msMain.PerformLayout();
            this.scMain.Panel1.ResumeLayout(false);
            this.scMain.Panel2.ResumeLayout(false);
            this.scMain.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbFolderIcon)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.tcMain.ResumeLayout(false);
            this.tpTextViewer.ResumeLayout(false);
            this.tpImagePreview.ResumeLayout(false);
            this.scImageViewer.Panel1.ResumeLayout(false);
            this.scImageViewer.Panel2.ResumeLayout(false);
            this.scImageViewer.Panel2.PerformLayout();
            this.scImageViewer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbImagePreview)).EndInit();
            this.cmsList.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip msMain;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.SplitContainer scMain;
        private System.Windows.Forms.TabControl tcMain;
        private System.Windows.Forms.TabPage tpHexViewer;
        private System.Windows.Forms.TabPage tpTextViewer;
        private System.Windows.Forms.ListView lsvMain;
        private System.Windows.Forms.ColumnHeader chName;
        private System.Windows.Forms.ColumnHeader chSize;
        private System.Windows.Forms.ContextMenuStrip cmsList;
        private System.Windows.Forms.ToolStripMenuItem exportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem importToolStripMenuItem;
        private System.Windows.Forms.ColumnHeader chOffset;
        private System.Windows.Forms.RichTextBox rtbTextViewer;
        private System.Windows.Forms.TabPage tpImagePreview;
        private System.Windows.Forms.PictureBox pbImagePreview;
        private System.Windows.Forms.SplitContainer scImageViewer;
        private System.Windows.Forms.FlowLayoutPanel flowImages;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportSelectionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem importAllToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem checkForUpdatesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblPath;
        private System.Windows.Forms.PictureBox pbFolderIcon;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblPageTotal;
        private System.Windows.Forms.TextBox txtPage;
        private System.Windows.Forms.Button btnLast;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Button btnFirst;
        private System.Windows.Forms.ToolStripMenuItem exportAllToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem importAllToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem gAMEBINToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem bGMNPSDATToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cALLNPSDATToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cOMMNPSDATToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sUPPNPSDATToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem allToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveAsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gAMEBINToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem bGMNPSDATToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem cALLNPSDATToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem cOMMNPSDATToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem sUPPNPSDATToolStripMenuItem1;
        private System.Windows.Forms.ToolTip ttCurrentFolder;
        private System.Windows.Forms.ToolStripMenuItem decryptTextToolStripMenuItem;
    }
}

