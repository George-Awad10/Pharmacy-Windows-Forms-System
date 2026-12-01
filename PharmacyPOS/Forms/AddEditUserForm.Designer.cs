namespace PharmacyPOS.Forms
{
    partial class AddEditUserForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle        = new Label();
            lblUsernameL    = new Label();
            txtUsername     = new TextBox();
            lblFullName     = new Label();
            txtFullName     = new TextBox();
            lblPassword     = new Label();
            txtPassword     = new TextBox();
            lblPasswordNote = new Label();
            lblRole         = new Label();
            cmbRole         = new ComboBox();
            btnSave         = new Button();
            btnCancel       = new Button();

            SuspendLayout();

            lblTitle.Font      = new Font("Arial", 13, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.Location  = new Point(15, 12);
            lblTitle.Size      = new Size(400, 30);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            lblUsernameL.Text     = "اسم المستخدم *";
            lblUsernameL.Font     = new Font("Arial", 10);
            lblUsernameL.Location = new Point(15, 55);
            lblUsernameL.AutoSize = true;

            txtUsername.Font     = new Font("Arial", 11);
            txtUsername.Location = new Point(15, 75);
            txtUsername.Size     = new Size(400, 28);

            lblFullName.Text     = "الاسم الكامل *";
            lblFullName.Font     = new Font("Arial", 10);
            lblFullName.Location = new Point(15, 115);
            lblFullName.AutoSize = true;

            txtFullName.Font     = new Font("Arial", 11);
            txtFullName.Location = new Point(15, 135);
            txtFullName.Size     = new Size(400, 28);

            lblPassword.Text     = "كلمة المرور *";
            lblPassword.Font     = new Font("Arial", 10);
            lblPassword.Location = new Point(15, 175);
            lblPassword.AutoSize = true;

            txtPassword.Font         = new Font("Arial", 11);
            txtPassword.Location     = new Point(15, 195);
            txtPassword.Size         = new Size(400, 28);
            txtPassword.PasswordChar = '●';

            lblPasswordNote.Text      = "(اترك فارغاً للإبقاء على كلمة المرور الحالية)";
            lblPasswordNote.Font      = new Font("Arial", 8);
            lblPasswordNote.ForeColor = Color.Gray;
            lblPasswordNote.Location  = new Point(15, 225);
            lblPasswordNote.AutoSize  = true;
            lblPasswordNote.Visible   = false;

            lblRole.Text     = "الدور";
            lblRole.Font     = new Font("Arial", 10);
            lblRole.Location = new Point(15, 250);
            lblRole.AutoSize = true;

            cmbRole.Font          = new Font("Arial", 11);
            cmbRole.Location      = new Point(15, 270);
            cmbRole.Size          = new Size(200, 28);
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Items.AddRange(new object[] { "Admin", "Cashier" });
            cmbRole.SelectedIndex = 1;

            btnSave.Text      = "💾 حفظ";
            btnSave.Font      = new Font("Arial", 11, FontStyle.Bold);
            btnSave.BackColor = Color.FromArgb(39, 174, 96);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Location  = new Point(15, 320);
            btnSave.Size      = new Size(180, 42);
            btnSave.Cursor    = Cursors.Hand;
            btnSave.Click    += new EventHandler(BtnSave_Click);

            btnCancel.Text      = "إلغاء";
            btnCancel.Font      = new Font("Arial", 11);
            btnCancel.BackColor = Color.FromArgb(149, 165, 166);
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Location  = new Point(205, 320);
            btnCancel.Size      = new Size(110, 42);
            btnCancel.Cursor    = Cursors.Hand;
            btnCancel.Click    += new EventHandler(BtnCancel_Click);

            this.Text            = "إضافة / تعديل مستخدم";
            this.Size            = new Size(450, 415);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.RightToLeft     = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.BackColor       = Color.White;

            this.Controls.AddRange(new Control[]
            {
                lblTitle, lblUsernameL, txtUsername, lblFullName, txtFullName,
                lblPassword, txtPassword, lblPasswordNote, lblRole, cmbRole,
                btnSave, btnCancel
            });

            ResumeLayout(false);
        }

        private Label     lblTitle;
        private Label     lblUsernameL;
        private TextBox   txtUsername;
        private Label     lblFullName;
        private TextBox   txtFullName;
        private Label     lblPassword;
        private TextBox   txtPassword;
        private Label     lblPasswordNote;
        private Label     lblRole;
        private ComboBox  cmbRole;
        private Button    btnSave;
        private Button    btnCancel;
    }
}
