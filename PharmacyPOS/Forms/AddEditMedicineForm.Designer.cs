namespace PharmacyPOS.Forms
{
    partial class AddEditMedicineForm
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
            lblBarcode      = new Label();
            txtBarcode      = new TextBox();
            lblName         = new Label();
            txtName         = new TextBox();
            lblPublicPrice  = new Label();
            numPublicPrice  = new NumericUpDown();
            lblPharmPrice   = new Label();
            numPharmPrice   = new NumericUpDown();
            lblPurchasePrice = new Label();
            numPurchasePrice = new NumericUpDown();
            lblCompany      = new Label();
            txtCompany      = new TextBox();
            lblNotes        = new Label();
            txtNotes        = new TextBox();
            btnSave         = new Button();
            btnCancel       = new Button();

            SuspendLayout();

            // lblTitle
            lblTitle.Font      = new Font("Arial", 13, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.Location  = new Point(15, 12);
            lblTitle.Size      = new Size(440, 30);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblBarcode / txtBarcode
            lblBarcode.Text     = "الباركود *";
            lblBarcode.Font     = new Font("Arial", 10);
            lblBarcode.Location = new Point(15, 55);
            lblBarcode.AutoSize = true;

            txtBarcode.Font     = new Font("Arial", 11);
            txtBarcode.Location = new Point(15, 75);
            txtBarcode.Size     = new Size(440, 28);

            // lblName / txtName
            lblName.Text     = "اسم الدواء *";
            lblName.Font     = new Font("Arial", 10);
            lblName.Location = new Point(15, 115);
            lblName.AutoSize = true;

            txtName.Font     = new Font("Arial", 11);
            txtName.Location = new Point(15, 135);
            txtName.Size     = new Size(440, 28);

            // سعر الجمهور
            lblPublicPrice.Text     = "سعر الجمهور (ج.م)";
            lblPublicPrice.Font     = new Font("Arial", 10);
            lblPublicPrice.Location = new Point(15, 175);
            lblPublicPrice.AutoSize = true;

            numPublicPrice.Font          = new Font("Arial", 11);
            numPublicPrice.DecimalPlaces = 2;
            numPublicPrice.Maximum       = 99999;
            numPublicPrice.Location      = new Point(15, 195);
            numPublicPrice.Size          = new Size(130, 28);

            // سعر الصيدلي
            lblPharmPrice.Text     = "سعر الصيدلي (ج.م)";
            lblPharmPrice.Font     = new Font("Arial", 10);
            lblPharmPrice.Location = new Point(165, 175);
            lblPharmPrice.AutoSize = true;

            numPharmPrice.Font          = new Font("Arial", 11);
            numPharmPrice.DecimalPlaces = 2;
            numPharmPrice.Maximum       = 99999;
            numPharmPrice.Location      = new Point(165, 195);
            numPharmPrice.Size          = new Size(130, 28);

            // سعر الشراء
            lblPurchasePrice.Text     = "سعر الشراء (ج.م)";
            lblPurchasePrice.Font     = new Font("Arial", 10);
            lblPurchasePrice.Location = new Point(315, 175);
            lblPurchasePrice.AutoSize = true;

            numPurchasePrice.Font          = new Font("Arial", 11);
            numPurchasePrice.DecimalPlaces = 2;
            numPurchasePrice.Maximum       = 99999;
            numPurchasePrice.Location      = new Point(315, 195);
            numPurchasePrice.Size          = new Size(140, 28);

            // الشركة
            lblCompany.Text     = "اسم الشركة";
            lblCompany.Font     = new Font("Arial", 10);
            lblCompany.Location = new Point(15, 238);
            lblCompany.AutoSize = true;

            txtCompany.Font     = new Font("Arial", 11);
            txtCompany.Location = new Point(15, 258);
            txtCompany.Size     = new Size(440, 28);

            // ملاحظات
            lblNotes.Text     = "ملاحظات";
            lblNotes.Font     = new Font("Arial", 10);
            lblNotes.Location = new Point(15, 300);
            lblNotes.AutoSize = true;

            txtNotes.Font      = new Font("Arial", 10);
            txtNotes.Location  = new Point(15, 320);
            txtNotes.Size      = new Size(440, 55);
            txtNotes.Multiline = true;

            // أزرار
            btnSave.Text      = "💾 حفظ";
            btnSave.Font      = new Font("Arial", 11, FontStyle.Bold);
            btnSave.BackColor = Color.FromArgb(39, 174, 96);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Location  = new Point(15, 395);
            btnSave.Size      = new Size(200, 42);
            btnSave.Cursor    = Cursors.Hand;
            btnSave.Click    += new EventHandler(BtnSave_Click);

            btnCancel.Text      = "إلغاء";
            btnCancel.Font      = new Font("Arial", 11);
            btnCancel.BackColor = Color.FromArgb(149, 165, 166);
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Location  = new Point(225, 395);
            btnCancel.Size      = new Size(130, 42);
            btnCancel.Cursor    = Cursors.Hand;
            btnCancel.Click    += new EventHandler(BtnCancel_Click);

            // Form
            this.Text            = "إضافة / تعديل دواء";
            this.Size            = new Size(490, 490);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.RightToLeft     = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.BackColor       = Color.White;

            this.Controls.AddRange(new Control[]
            {
                lblTitle, lblBarcode, txtBarcode, lblName, txtName,
                lblPublicPrice, numPublicPrice, lblPharmPrice, numPharmPrice,
                lblPurchasePrice, numPurchasePrice, lblCompany, txtCompany,
                lblNotes, txtNotes, btnSave, btnCancel
            });

            ResumeLayout(false);
        }

        private Label         lblTitle;
        private Label         lblBarcode;
        private TextBox       txtBarcode;
        private Label         lblName;
        private TextBox       txtName;
        private Label         lblPublicPrice;
        private NumericUpDown numPublicPrice;
        private Label         lblPharmPrice;
        private NumericUpDown numPharmPrice;
        private Label         lblPurchasePrice;
        private NumericUpDown numPurchasePrice;
        private Label         lblCompany;
        private TextBox       txtCompany;
        private Label         lblNotes;
        private TextBox       txtNotes;
        private Button        btnSave;
        private Button        btnCancel;
    }
}
