using PharmacyPOS.Helpers;
using PharmacyPOS.Services;

namespace PharmacyPOS.Forms
{
    public partial class LoginForm : Form
    {
        private readonly UserService _userService = new();

        public LoginForm()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            txtUsername.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) txtPassword.Focus(); };
            txtPassword.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) BtnLogin_Click(s, e); };
            txtUsername.TextChanged += (s, e) => lblError.Visible = false;
            txtPassword.TextChanged += (s, e) => lblError.Visible = false;
            this.Shown += (s, e) => txtUsername.Focus();
        }

        private async void BtnLogin_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username))
            { ShowError("أدخل اسم المستخدم"); txtUsername.Focus(); return; }
            if (string.IsNullOrEmpty(password))
            { ShowError("أدخل كلمة المرور"); txtPassword.Focus(); return; }

            btnLogin.Enabled = false;
            btnLogin.Text = "⏳ جاري التحقق...";
            this.Cursor = Cursors.WaitCursor;

            try
            {
                var user = await Task.Run(() => _userService.Login(username, password));

                if (user == null)
                {
                    ShowError("❌ اسم المستخدم أو كلمة المرور غير صحيحة");
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                SessionHelper.Login(user);
                Form nextForm = user.IsAdmin ? new AdminDashboardForm() : new POSForm();
                nextForm.FormClosed += (s2, args) =>
                {
                    SessionHelper.Logout();
                    this.Show();
                    txtPassword.Clear();
                    txtUsername.Focus();
                };
                this.Hide();
                nextForm.Show();
            }
            catch (Exception ex) { ShowError($"خطأ: {ex.Message}"); }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "🔐 تسجيل الدخول";
                this.Cursor = Cursors.Default;
            }
        }

        private void ShowError(string msg)
        {
            lblError.Text = msg;
            lblError.Visible = true;
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
