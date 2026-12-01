using PharmacyPOS.Helpers;
using PharmacyPOS.Models;
using PharmacyPOS.Services;

namespace PharmacyPOS.Forms
{
    public partial class AddEditMedicineForm : Form
    {
        private readonly MedicineService _service = new();
        private readonly Medicine? _existing;
        private readonly bool _isEdit;

        public AddEditMedicineForm(Medicine? medicine = null)
        {
            InitializeComponent();
            _existing = medicine;
            _isEdit   = medicine != null;
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = _isEdit ? "تعديل دواء" : "إضافة دواء جديد";
            lblTitle.Text = _isEdit ? "✏️ تعديل دواء" : "➕ إضافة دواء جديد";

            if (_isEdit && _existing != null)
            {
                txtBarcode.Text          = _existing.Barcode;
                txtName.Text             = _existing.MedicineName;
                numPublicPrice.Value     = _existing.PublicPrice;
                numPharmPrice.Value      = _existing.PharmacistPrice;
                numPurchasePrice.Value   = _existing.PurchasePrice;
                txtCompany.Text          = _existing.CompanyName ?? "";
                txtNotes.Text            = _existing.Notes ?? "";
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBarcode.Text))
            { MessageHelper.ShowWarning("أدخل الباركود"); txtBarcode.Focus(); return; }
            if (string.IsNullOrWhiteSpace(txtName.Text))
            { MessageHelper.ShowWarning("أدخل اسم الدواء"); txtName.Focus(); return; }

            try
            {
                var medicine = new Medicine
                {
                    Id              = _existing?.Id ?? 0,
                    Barcode         = txtBarcode.Text.Trim(),
                    MedicineName    = txtName.Text.Trim(),
                    PublicPrice     = numPublicPrice.Value,
                    PharmacistPrice = numPharmPrice.Value,
                    PurchasePrice   = numPurchasePrice.Value,
                    CompanyName     = string.IsNullOrWhiteSpace(txtCompany.Text) ? null : txtCompany.Text.Trim(),
                    Notes           = string.IsNullOrWhiteSpace(txtNotes.Text)   ? null : txtNotes.Text.Trim()
                };

                if (_isEdit) _service.Update(medicine);
                else         _service.Add(medicine);

                MessageHelper.ShowSuccess(_isEdit ? "تم تحديث الدواء بنجاح" : "تمت إضافة الدواء بنجاح");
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
