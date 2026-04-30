namespace SmartFileOrganizer
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnSelectFolder = new Button();
            btnScan = new Button();
            btnOrganize = new Button();
            btnUndo = new Button();
            lblFolder = new Label();
            listBoxPreview = new ListBox();
            lblTitle = new Label();
            lblPreviewHeader = new Label();
            lblStatus = new Label();
            panelTop = new Panel();
            panelButtons = new Panel();
            panelMain = new Panel();

            panelTop.SuspendLayout();
            panelButtons.SuspendLayout();
            panelMain.SuspendLayout();
            SuspendLayout();

            // ── panelTop — dark header bar ────────────────────────────────────
            panelTop.BackColor = Color.FromArgb(30, 30, 45);
            panelTop.Dock = DockStyle.Top;
            panelTop.Height = 70;
            panelTop.Controls.Add(lblTitle);

            // lblTitle
            lblTitle.Text = "🗂  Smart File Organizer";
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 18);

            // ── panelButtons — button row ─────────────────────────────────────
            panelButtons.BackColor = Color.FromArgb(245, 245, 250);
            panelButtons.Dock = DockStyle.Top;
            panelButtons.Height = 90;
            panelButtons.Padding = new Padding(20, 15, 20, 15);
            panelButtons.Controls.Add(btnUndo);
            panelButtons.Controls.Add(btnOrganize);
            panelButtons.Controls.Add(btnScan);
            panelButtons.Controls.Add(btnSelectFolder);

            // btnSelectFolder
            btnSelectFolder.Text = "📁  Select Folder";
            btnSelectFolder.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btnSelectFolder.BackColor = Color.FromArgb(70, 130, 180);
            btnSelectFolder.ForeColor = Color.White;
            btnSelectFolder.FlatStyle = FlatStyle.Flat;
            btnSelectFolder.FlatAppearance.BorderSize = 0;
            btnSelectFolder.Size = new Size(160, 48);
            btnSelectFolder.Location = new Point(20, 18);
            btnSelectFolder.Cursor = Cursors.Hand;
            btnSelectFolder.Click += btnSelectFolder_Click;

            // btnScan
            btnScan.Text = "🔍  Scan Files";
            btnScan.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btnScan.BackColor = Color.FromArgb(100, 160, 100);
            btnScan.ForeColor = Color.White;
            btnScan.FlatStyle = FlatStyle.Flat;
            btnScan.FlatAppearance.BorderSize = 0;
            btnScan.Size = new Size(160, 48);
            btnScan.Location = new Point(193, 18);
            btnScan.Cursor = Cursors.Hand;
            btnScan.Click += btnScan_Click;

            // btnOrganize
            btnOrganize.Text = "✅  Organize Files";
            btnOrganize.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btnOrganize.BackColor = Color.FromArgb(180, 90, 90);
            btnOrganize.ForeColor = Color.White;
            btnOrganize.FlatStyle = FlatStyle.Flat;
            btnOrganize.FlatAppearance.BorderSize = 0;
            btnOrganize.Size = new Size(160, 48);
            btnOrganize.Location = new Point(366, 18);
            btnOrganize.Cursor = Cursors.Hand;
            btnOrganize.Click += btnOrganize_Click;

            // btnUndo — Undo / Reset
            btnUndo.Text = "↩  Undo & Reset";
            btnUndo.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btnUndo.BackColor = Color.FromArgb(140, 100, 180);
            btnUndo.ForeColor = Color.White;
            btnUndo.FlatStyle = FlatStyle.Flat;
            btnUndo.FlatAppearance.BorderSize = 0;
            btnUndo.Size = new Size(160, 48);
            btnUndo.Location = new Point(539, 18);
            btnUndo.Cursor = Cursors.Hand;
            btnUndo.Click += btnUndo_Click;

            // ── panelMain — main content area ─────────────────────────────────
            panelMain.BackColor = Color.White;
            panelMain.Dock = DockStyle.Fill;
            panelMain.Padding = new Padding(20, 10, 20, 20);
            panelMain.Controls.Add(listBoxPreview);
            panelMain.Controls.Add(lblPreviewHeader);
            panelMain.Controls.Add(lblFolder);
            panelMain.Controls.Add(lblStatus);

            // lblFolder
            lblFolder.Text = "No folder selected";
            lblFolder.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblFolder.ForeColor = Color.FromArgb(120, 120, 130);
            lblFolder.AutoSize = false;
            lblFolder.Size = new Size(740, 22);
            lblFolder.Location = new Point(20, 10);
            lblFolder.Click += lblFolder_Click;

            // lblPreviewHeader
            lblPreviewHeader.Text = "PREVIEW";
            lblPreviewHeader.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblPreviewHeader.ForeColor = Color.FromArgb(150, 150, 160);
            lblPreviewHeader.AutoSize = true;
            lblPreviewHeader.Location = new Point(20, 38);

            // listBoxPreview
            listBoxPreview.Font = new Font("Consolas", 9.5F);
            listBoxPreview.ForeColor = Color.FromArgb(40, 40, 50);
            listBoxPreview.BackColor = Color.FromArgb(250, 250, 252);
            listBoxPreview.BorderStyle = BorderStyle.FixedSingle;
            listBoxPreview.FormattingEnabled = true;
            listBoxPreview.Location = new Point(20, 60);
            listBoxPreview.Size = new Size(740, 290);
            listBoxPreview.TabIndex = 4;

            // lblStatus
            lblStatus.Text = "";
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblStatus.ForeColor = Color.FromArgb(100, 160, 100);
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(20, 360);

            // ── MainForm ──────────────────────────────────────────────────────
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 530);
            BackColor = Color.White;
            Text = "Smart File Organizer";
            MinimumSize = new Size(820, 570);
            StartPosition = FormStartPosition.CenterScreen;
            Controls.Add(panelMain);
            Controls.Add(panelButtons);
            Controls.Add(panelTop);

            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelButtons.ResumeLayout(false);
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            ResumeLayout(false);
        }

        private Button btnSelectFolder;
        private Button btnScan;
        private Button btnOrganize;
        private Button btnUndo;
        private Label lblFolder;
        private Label lblTitle;
        private Label lblPreviewHeader;
        private Label lblStatus;
        private ListBox listBoxPreview;
        private Panel panelTop;
        private Panel panelButtons;
        private Panel panelMain;
    }
}