using PharmacyPOS.Helpers;
using PharmacyPOS.Models;
using PharmacyPOS.Services;

namespace PharmacyPOS.Forms
{
    public partial class MedicineManagementForm : Form
    {
        private readonly MedicineService _service = new();
        private readonly System.Windows.Forms.Timer _searchTimer = new() { Interval = 350 };

        public MedicineManagementForm()
        {
            InitializeComponent();
            SetupSearch();
            LoadMedicines();
        }

        private void SetupSearch()
        {
            _searchTimer.Tick += (s, e) => { _searchTimer.Stop(); LoadMedicines(txtSearch.Text); };
            txtSearch.TextChanged += (s, e) => { _searchTimer.Stop(); _searchTimer.Start(); };

            // Style alternating rows
            dgvMedicines.RowsAdded += (s, e) =>
            {
                for (int i = e.RowIndex; i < e.RowIndex + e.RowCount; i++)
                {
                    if (i >= dgvMedicines.Rows.Count) break;
                    dgvMedicines.Rows[i].DefaultCellStyle.BackColor =
                        i % 2 == 0 ? Color.White : Color.FromArgb(248, 250, 252);
                }
            };
        }

        private void LoadMedicines(string keyword = "")
        {
            try
            {
                var list = string.IsNullOrWhiteSpace(keyword)
                    ? _service.GetAll()
                    : _service.Search(keyword);

                dgvMedicines.Rows.Clear();
                foreach (var m in list)
                    dgvMedicines.Rows.Add(
                        m.Id,
                        m.Barcode,
                        m.MedicineName,
                        m.PublicPrice.ToString("F2") + " ج.م",
                        m.PharmacistPrice.ToString("F2") + " ج.م",
                        m.PurchasePrice.ToString("F2") + " ج.م",
                        m.CompanyName ?? "—");

                lblCount.Text = $"إجمالي: {list.Count} دواء";
            }
            catch (Exception ex) { MessageHelper.ShowError(ex.Message); }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using var frm = new AddEditMedicineForm();
            if (frm.ShowDialog() == DialogResult.OK) LoadMedicines(txtSearch.Text);
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvMedicines.CurrentRow == null) return;
            int id = (int)dgvMedicines.CurrentRow.Cells[0].Value;
            var medicine = _service.GetById(id);
            if (medicine == null) return;
            using var frm = new AddEditMedicineForm(medicine);
            if (frm.ShowDialog() == DialogResult.OK) LoadMedicines(txtSearch.Text);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMedicines.CurrentRow == null) return;
            int id = (int)dgvMedicines.CurrentRow.Cells[0].Value;
            string name = dgvMedicines.CurrentRow.Cells[2].Value?.ToString() ?? "";
            if (!MessageHelper.Confirm($"هل تريد حذف الدواء:\n\n\"{name}\" ؟")) return;
            try { _service.Delete(id); LoadMedicines(txtSearch.Text); }
            catch (Exception ex) { MessageHelper.ShowError(ex.Message); }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
