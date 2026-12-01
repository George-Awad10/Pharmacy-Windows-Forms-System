using PharmacyPOS.Helpers;

namespace PharmacyPOS.Forms
{
    public partial class AdminDashboardForm : Form
    {
        // Track which tabs have been loaded already
        private readonly HashSet<int> _loadedTabs = new();

        public AdminDashboardForm()
        {
            InitializeComponent();
            SetupDashboard();
        }

        private void SetupDashboard()
        {
            lblWelcome.Text = $"👋 مرحباً، {SessionHelper.CurrentUser?.FullName}";

            // Load first tab immediately
            LoadTab(0);

            // Load remaining tabs lazily when selected
            tabControl.SelectedIndexChanged += (s, e) => LoadTab(tabControl.SelectedIndex);
        }

        private void LoadTab(int index)
        {
            if (_loadedTabs.Contains(index)) return;
            _loadedTabs.Add(index);

            try
            {
                Form? childForm = index switch
                {
                    0 => new MedicineManagementForm(),
                    1 => new ExcelImportForm(),
                    2 => new UserManagementForm(),
                    3 => new SalesReportForm(),
                    _ => null
                };

                if (childForm == null) return;

                var tab = tabControl.TabPages[index];
                tab.Controls.Clear();

                childForm.TopLevel          = false;
                childForm.FormBorderStyle   = FormBorderStyle.None;
                childForm.Dock              = DockStyle.Fill;
                childForm.RightToLeft       = RightToLeft.Yes;
                childForm.RightToLeftLayout = true;

                tab.Controls.Add(childForm);
                childForm.Show();
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError($"خطأ في تحميل الشاشة:\n{ex.Message}");
            }
        }

        private void BtnOpenPOS_Click(object sender, EventArgs e)
        {
            var pos = new POSForm();
            pos.Show();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            if (!MessageHelper.Confirm("هل تريد تسجيل الخروج؟")) return;
            SessionHelper.Logout();
            new LoginForm().Show();
            this.Close();
        }
    }
}
