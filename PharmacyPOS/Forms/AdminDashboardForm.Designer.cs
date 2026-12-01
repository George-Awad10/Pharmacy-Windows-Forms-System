namespace PharmacyPOS.Forms
{
    partial class AdminDashboardForm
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
            pnlTopBtns = new Panel();
            btnLogout = new Button();
            btnOpenPOS = new Button();
            lblWelcome = new Label();
            tabControl = new TabControl();
            tabMedicines = new TabPage();
            tabImport = new TabPage();
            tabUsers = new TabPage();
            tabReports = new TabPage();
            pnlTop.SuspendLayout();
            pnlTopBtns.SuspendLayout();
            tabControl.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(26, 37, 47);
            pnlTop.Controls.Add(pnlTopBtns);
            pnlTop.Controls.Add(lblWelcome);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(15, 0, 15, 0);
            pnlTop.Size = new Size(1006, 58);
            pnlTop.TabIndex = 1;
            // 
            // pnlTopBtns
            // 
            pnlTopBtns.BackColor = Color.Transparent;
            pnlTopBtns.Controls.Add(btnLogout);
            pnlTopBtns.Controls.Add(btnOpenPOS);
            pnlTopBtns.Dock = DockStyle.Left;
            pnlTopBtns.Location = new Point(15, 0);
            pnlTopBtns.Name = "pnlTopBtns";
            pnlTopBtns.Size = new Size(260, 58);
            pnlTopBtns.TabIndex = 0;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(192, 57, 43);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Dock = DockStyle.Left;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Arial", 10F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(145, 0);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(125, 58);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "🚪 تسجيل الخروج";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += BtnLogout_Click;
            // 
            // btnOpenPOS
            // 
            btnOpenPOS.BackColor = Color.FromArgb(39, 174, 96);
            btnOpenPOS.Cursor = Cursors.Hand;
            btnOpenPOS.Dock = DockStyle.Left;
            btnOpenPOS.FlatAppearance.BorderSize = 0;
            btnOpenPOS.FlatStyle = FlatStyle.Flat;
            btnOpenPOS.Font = new Font("Arial", 10F, FontStyle.Bold);
            btnOpenPOS.ForeColor = Color.White;
            btnOpenPOS.Location = new Point(0, 0);
            btnOpenPOS.Name = "btnOpenPOS";
            btnOpenPOS.Size = new Size(145, 58);
            btnOpenPOS.TabIndex = 1;
            btnOpenPOS.Text = "🖥️ فتح الكاشير";
            btnOpenPOS.UseVisualStyleBackColor = false;
            btnOpenPOS.Click += BtnOpenPOS_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.Dock = DockStyle.Fill;
            lblWelcome.Font = new Font("Arial", 12F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.Location = new Point(15, 0);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(976, 58);
            lblWelcome.TabIndex = 1;
            lblWelcome.TextAlign = ContentAlignment.MiddleRight;
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabMedicines);
            tabControl.Controls.Add(tabImport);
            tabControl.Controls.Add(tabUsers);
            tabControl.Controls.Add(tabReports);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Font = new Font("Arial", 11F, FontStyle.Bold);
            tabControl.Location = new Point(0, 58);
            tabControl.Name = "tabControl";
            tabControl.Padding = new Point(18, 8);
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(1006, 545);
            tabControl.TabIndex = 0;
            // 
            // tabMedicines
            // 
            tabMedicines.BackColor = Color.White;
            tabMedicines.Location = new Point(4, 40);
            tabMedicines.Name = "tabMedicines";
            tabMedicines.Size = new Size(998, 501);
            tabMedicines.TabIndex = 0;
            tabMedicines.Text = "  💊 الأدوية  ";
            // 
            // tabImport
            // 
            tabImport.BackColor = Color.White;
            tabImport.Location = new Point(4, 40);
            tabImport.Name = "tabImport";
            tabImport.Padding = new Padding(8);
            tabImport.Size = new Size(998, 501);
            tabImport.TabIndex = 1;
            tabImport.Text = "  📥 Excel  ";
            // 
            // tabUsers
            // 
            tabUsers.BackColor = Color.White;
            tabUsers.Location = new Point(4, 40);
            tabUsers.Name = "tabUsers";
            tabUsers.Size = new Size(998, 501);
            tabUsers.TabIndex = 2;
            tabUsers.Text = "  👥 المستخدمون  ";
            // 
            // tabReports
            // 
            tabReports.BackColor = Color.White;
            tabReports.Location = new Point(4, 40);
            tabReports.Name = "tabReports";
            tabReports.Size = new Size(192, 56);
            tabReports.TabIndex = 3;
            tabReports.Text = "  📊 التقارير  ";
            // 
            // AdminDashboardForm
            // 
            BackColor = Color.FromArgb(240, 244, 248);
            ClientSize = new Size(1006, 603);
            Controls.Add(tabControl);
            Controls.Add(pnlTop);
            MinimumSize = new Size(1024, 650);
            Name = "AdminDashboardForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Text = "لوحة الإدارة — PharmacyPOS";
            WindowState = FormWindowState.Maximized;
            pnlTop.ResumeLayout(false);
            pnlTopBtns.ResumeLayout(false);
            tabControl.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel     pnlTop;
        private Label     lblWelcome;
        private Panel     pnlTopBtns;
        private Button    btnOpenPOS;
        private Button    btnLogout;
        private TabControl tabControl;
        private TabPage   tabMedicines;
        private TabPage   tabImport;
        private TabPage   tabUsers;
        private TabPage   tabReports;
    }
}
