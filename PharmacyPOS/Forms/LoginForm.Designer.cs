namespace PharmacyPOS.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlTop = new Panel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            pnlForm = new Panel();
            lblError = new Label();
            btnLogin = new Button();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtUsername = new TextBox();
            lblUsername = new Label();
            pnlTop.SuspendLayout();
            pnlForm.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(26, 37, 47);
            pnlTop.Controls.Add(lblSubtitle);
            pnlTop.Controls.Add(lblTitle);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(422, 100);
            pnlTop.TabIndex = 1;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Dock = DockStyle.Bottom;
            lblSubtitle.Font = new Font("Arial", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(180, 200, 220);
            lblSubtitle.Location = new Point(0, 70);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(422, 30);
            lblSubtitle.TabIndex = 0;
            lblSubtitle.Text = "نظام إدارة الكاشير";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Arial", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(0, 10, 0, 0);
            lblTitle.Size = new Size(422, 60);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "💊 صيدلية النور";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Click += lblTitle_Click;
            // 
            // pnlForm
            // 
            pnlForm.Controls.Add(lblError);
            pnlForm.Controls.Add(btnLogin);
            pnlForm.Controls.Add(txtPassword);
            pnlForm.Controls.Add(lblPassword);
            pnlForm.Controls.Add(txtUsername);
            pnlForm.Controls.Add(lblUsername);
            pnlForm.Dock = DockStyle.Fill;
            pnlForm.Location = new Point(0, 100);
            pnlForm.Name = "pnlForm";
            pnlForm.Padding = new Padding(40, 20, 40, 20);
            pnlForm.Size = new Size(422, 243);
            pnlForm.TabIndex = 0;
            // 
            // lblError
            // 
            lblError.Font = new Font("Arial", 9F);
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(40, 228);
            lblError.Name = "lblError";
            lblError.Size = new Size(340, 30);
            lblError.TabIndex = 0;
            lblError.TextAlign = ContentAlignment.MiddleCenter;
            lblError.Visible = false;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(39, 174, 96);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Arial", 11F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(40, 175);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(340, 45);
            btnLogin.TabIndex = 1;
            btnLogin.Text = "🔐 تسجيل الدخول";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += BtnLogin_Click;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Arial", 12F);
            txtPassword.Location = new Point(40, 125);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new Size(340, 30);
            txtPassword.TabIndex = 2;
            txtPassword.TextAlign = HorizontalAlignment.Right;
            // 
            // lblPassword
            // 
            lblPassword.Font = new Font("Arial", 10F);
            lblPassword.Location = new Point(40, 100);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(340, 22);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "كلمة المرور:";
            lblPassword.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Arial", 12F);
            txtUsername.Location = new Point(40, 55);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(340, 30);
            txtUsername.TabIndex = 4;
            txtUsername.TextAlign = HorizontalAlignment.Right;
            // 
            // lblUsername
            // 
            lblUsername.Font = new Font("Arial", 10F);
            lblUsername.Location = new Point(39, 30);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(340, 22);
            lblUsername.TabIndex = 5;
            lblUsername.Text = "اسم المستخدم:";
            lblUsername.TextAlign = ContentAlignment.MiddleRight;
            // 
            // LoginForm
            // 
            BackColor = Color.White;
            ClientSize = new Size(422, 343);
            Controls.Add(pnlForm);
            Controls.Add(pnlTop);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "LoginForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "تسجيل الدخول — PharmacyPOS";
            pnlTop.ResumeLayout(false);
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ResumeLayout(false);
        }

        private Panel   pnlTop;
        private Label   lblTitle;
        private Label   lblSubtitle;
        private Panel   pnlForm;
        private Label   lblUsername;
        private TextBox txtUsername;
        private Label   lblPassword;
        private TextBox txtPassword;
        private Button  btnLogin;
        private Label   lblError;
    }
}
