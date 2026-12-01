using PharmacyPOS.Helpers;
using PharmacyPOS.Models;
using PharmacyPOS.Services;

namespace PharmacyPOS.Forms
{
    public partial class UserManagementForm : Form
    {
        private readonly UserService _service = new();

        public UserManagementForm()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                var users = _service.GetAllUsers();
                dgvUsers.Rows.Clear();
                foreach (var u in users)
                    dgvUsers.Rows.Add(u.Id, u.Username, u.FullName, u.Role,
                        u.CreatedAt.ToString("dd/MM/yyyy"));
            }
            catch (Exception ex) { MessageHelper.ShowError(ex.Message); }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using var frm = new AddEditUserForm();
            if (frm.ShowDialog() == DialogResult.OK) LoadUsers();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;
            int id     = (int)dgvUsers.CurrentRow.Cells[0].Value;
            string role = dgvUsers.CurrentRow.Cells[3].Value?.ToString() ?? "";
            var user = new User
            {
                Id       = id,
                Username = dgvUsers.CurrentRow.Cells[1].Value?.ToString() ?? "",
                FullName = dgvUsers.CurrentRow.Cells[2].Value?.ToString() ?? "",
                Role     = role
            };
            using var frm = new AddEditUserForm(user);
            if (frm.ShowDialog() == DialogResult.OK) LoadUsers();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;
            int id = (int)dgvUsers.CurrentRow.Cells[0].Value;

            if (id == SessionHelper.CurrentUser?.Id)
            { MessageHelper.ShowWarning("لا يمكن حذف حسابك الحالي!"); return; }

            string name = dgvUsers.CurrentRow.Cells[2].Value?.ToString() ?? "";
            if (!MessageHelper.Confirm($"هل تريد حذف المستخدم '{name}'؟")) return;

            try { _service.DeleteUser(id); LoadUsers(); }
            catch (Exception ex) { MessageHelper.ShowError(ex.Message); }
        }
    }
}
