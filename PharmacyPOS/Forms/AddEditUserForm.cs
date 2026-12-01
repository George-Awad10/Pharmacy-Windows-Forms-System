using PharmacyPOS.Helpers;
using PharmacyPOS.Models;
using PharmacyPOS.Services;

namespace PharmacyPOS.Forms
{
    public partial class AddEditUserForm : Form
    {
        private readonly UserService _service = new();
        private readonly User? _existing;
        private readonly bool _isEdit;

        public AddEditUserForm(User? user = null)
        {
            InitializeComponent();
            _existing = user;
            _isEdit   = user != null;
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text     = _isEdit ? "تعديل مستخدم" : "إضافة مستخدم جديد";
            lblTitle.Text = _isEdit ? "✏️ تعديل مستخدم" : "➕ إضافة مستخدم جديد";

            if (_isEdit && _existing != null)
            {
                txtUsername.Text    = _existing.Username;
                txtUsername.Enabled = false;
                txtFullName.Text    = _existing.FullName;
                cmbRole.SelectedItem = _existing.Role;
                lblPasswordNote.Visible = true;
                lblPassword.Text        = "كلمة المرور الجديدة (اتركها فارغة للإبقاء):";
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!_isEdit && string.IsNullOrWhiteSpace(txtUsername.Text))
            { MessageHelper.ShowWarning("أدخل اسم المستخدم"); txtUsername.Focus(); return; }
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            { MessageHelper.ShowWarning("أدخل الاسم الكامل"); txtFullName.Focus(); return; }
            if (!_isEdit && string.IsNullOrWhiteSpace(txtPassword.Text))
            { MessageHelper.ShowWarning("أدخل كلمة المرور"); txtPassword.Focus(); return; }

            try
            {
                if (_isEdit && _existing != null)
                {
                    var updated = new User
                    {
                        Id       = _existing.Id,
                        Username = _existing.Username,
                        FullName = txtFullName.Text.Trim(),
                        Role     = cmbRole.SelectedItem?.ToString() ?? "Cashier"
                    };
                    string? newPass = string.IsNullOrWhiteSpace(txtPassword.Text)
                        ? null : txtPassword.Text;
                    _service.UpdateUser(updated, newPass);
                    MessageHelper.ShowSuccess("تم تحديث المستخدم بنجاح");
                }
                else
                {
                    var newUser = new User
                    {
                        Username = txtUsername.Text.Trim(),
                        FullName = txtFullName.Text.Trim(),
                        Role     = cmbRole.SelectedItem?.ToString() ?? "Cashier"
                    };
                    _service.AddUser(newUser, txtPassword.Text);
                    MessageHelper.ShowSuccess("تمت إضافة المستخدم بنجاح");
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex) { MessageHelper.ShowError(ex.Message); }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
