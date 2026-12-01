namespace PharmacyPOS.Forms
{
    partial class ExcelImportForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle     = new Label();
            lblInstr     = new Label();
            txtFilePath  = new TextBox();
            btnBrowse    = new Button();
            btnImport    = new Button();
            lblStatus    = new Label();
            rtbLog       = new RichTextBox();
            pnlTemplate  = new Panel();
            lblTemplate  = new Label();

            SuspendLayout();

            // lblTitle
            lblTitle.Text      = "📥 استيراد الأدوية من Excel";
            lblTitle.Font      = new Font("Arial", 13, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.Location  = new Point(15, 15);
            lblTitle.Size      = new Size(600, 30);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // pnlTemplate (تعليمات التنسيق)
            pnlTemplate.BackColor  = Color.FromArgb(232, 245, 253);
            pnlTemplate.BorderStyle = BorderStyle.FixedSingle;
            pnlTemplate.Location   = new Point(15, 55);
            pnlTemplate.Size       = new Size(600, 60);
            pnlTemplate.Controls.Add(lblTemplate);

            lblTemplate.Text      = "📋 تنسيق الملف المطلوب:\r\n" +
                                    "العمود A: الباركود   |   العمود B: اسم الدواء   |   العمود C: سعر الجمهور\r\n" +
                                    "الصف الأول: عناوين (سيتم تخطيه تلقائياً)";
            lblTemplate.Font      = new Font("Arial", 9);
            lblTemplate.ForeColor = Color.FromArgb(41, 128, 185);
            lblTemplate.Dock      = DockStyle.Fill;
            lblTemplate.Padding   = new Padding(8, 5, 8, 5);

            // lblInstr
            lblInstr.Text      = "اختر ملف Excel:";
            lblInstr.Font      = new Font("Arial", 10);
            lblInstr.Location  = new Point(15, 130);
            lblInstr.AutoSize  = true;

            // txtFilePath
            txtFilePath.Font     = new Font("Arial", 10);
            txtFilePath.ReadOnly = true;
            txtFilePath.Location = new Point(15, 152);
            txtFilePath.Size     = new Size(480, 28);
            txtFilePath.BackColor = Color.White;

            // btnBrowse
            btnBrowse.Text      = "📂 تصفح";
            btnBrowse.Font      = new Font("Arial", 10, FontStyle.Bold);
            btnBrowse.BackColor = Color.FromArgb(52, 73, 94);
            btnBrowse.ForeColor = Color.White;
            btnBrowse.FlatStyle = FlatStyle.Flat;
            btnBrowse.FlatAppearance.BorderSize = 0;
            btnBrowse.Location  = new Point(505, 150);
            btnBrowse.Size      = new Size(110, 32);
            btnBrowse.Cursor    = Cursors.Hand;
            btnBrowse.Click    += new EventHandler(BtnBrowse_Click);

            // btnImport
            btnImport.Text      = "📥 استيراد";
            btnImport.Font      = new Font("Arial", 11, FontStyle.Bold);
            btnImport.BackColor = Color.FromArgb(39, 174, 96);
            btnImport.ForeColor = Color.White;
            btnImport.FlatStyle = FlatStyle.Flat;
            btnImport.FlatAppearance.BorderSize = 0;
            btnImport.Location  = new Point(15, 196);
            btnImport.Size      = new Size(200, 40);
            btnImport.Cursor    = Cursors.Hand;
            btnImport.Enabled   = false;
            btnImport.Click    += new EventHandler(BtnImport_Click);

            // lblStatus
            lblStatus.Text      = "في انتظار اختيار الملف...";
            lblStatus.Font      = new Font("Arial", 10);
            lblStatus.ForeColor = Color.Gray;
            lblStatus.Location  = new Point(230, 208);
            lblStatus.Size      = new Size(385, 22);

            // rtbLog
            rtbLog.Font      = new Font("Consolas", 10);
            rtbLog.ReadOnly  = true;
            rtbLog.BackColor = Color.FromArgb(30, 39, 46);
            rtbLog.ForeColor = Color.FromArgb(236, 240, 241);
            rtbLog.Location  = new Point(15, 250);
            rtbLog.Size      = new Size(600, 200);
            rtbLog.BorderStyle = BorderStyle.None;

            // Form
            this.RightToLeft     = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.BackColor       = Color.White;

            this.Controls.AddRange(new Control[]
            {
                lblTitle, pnlTemplate, lblInstr, txtFilePath,
                btnBrowse, btnImport, lblStatus, rtbLog
            });

            ResumeLayout(false);
        }

        private Label      lblTitle;
        private Label      lblInstr;
        private TextBox    txtFilePath;
        private Button     btnBrowse;
        private Button     btnImport;
        private Label      lblStatus;
        private RichTextBox rtbLog;
        private Panel      pnlTemplate;
        private Label      lblTemplate;
    }
}
