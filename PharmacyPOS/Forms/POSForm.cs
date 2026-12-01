using PharmacyPOS.Helpers;
using PharmacyPOS.Models;
using PharmacyPOS.Services;

namespace PharmacyPOS.Forms
{
    public partial class POSForm : Form
    {
        private readonly MedicineService _medicineService = new();
        private readonly SaleService _saleService = new();
        private Medicine? _currentMedicine;
        private List<CartItem> _cartItems = new();
        private Sale? _lastSale; // سيحتفظ بآخر فاتورة تم بيعها بنجاح دون تصفير مباغت
        private readonly System.Windows.Forms.Timer _clockTimer = new() { Interval = 1000 };

        public POSForm()
        {
            InitializeComponent();
            SetupClock();
            SetupBarcodeInput();
            SetupCartRowStyle();
            SetupDiscount();
            UpdateTotal();
        }

        // ── Clock ────────────────────────────────────────────────────
        private void SetupClock()
        {
            lblCashier.Text = $"👤 {SessionHelper.CurrentUser?.FullName}";
            UpdateClock();
            _clockTimer.Tick += (s, e) => UpdateClock();
            _clockTimer.Start();
        }
        private void UpdateClock()
            => lblDateTime.Text = DateTime.Now.ToString("dd/MM/yyyy   HH:mm:ss");

        // ── Barcode Input ────────────────────────────────────────────
        private void SetupBarcodeInput()
        {
            this.Activated += (s, e) => txtBarcode.Focus();
            txtBarcode.KeyDown += TxtBarcode_KeyDown;
        }

        private void TxtBarcode_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SearchProduct(txtBarcode.Text.Trim());
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            bool isAlphaNum = (keyData >= Keys.A && keyData <= Keys.Z)
                           || (keyData >= Keys.D0 && keyData <= Keys.D9)
                           || (keyData >= Keys.NumPad0 && keyData <= Keys.NumPad9);
            if (isAlphaNum && !txtBarcode.Focused && !numQty.Focused && !numDiscount.Focused)
                txtBarcode.Focus();
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // ── Search ───────────────────────────────────────────────────
        private void SearchProduct(string keyword)
        {
            if (string.IsNullOrEmpty(keyword)) return;

            var medicine = _medicineService.GetByBarcode(keyword);

            if (medicine == null)
            {
                var results = _medicineService.Search(keyword);
                if (results.Count == 1) medicine = results[0];
                else if (results.Count > 1) medicine = ShowSelectionDialog(results);
            }

            if (medicine == null)
            {
                ShowNotFound();
                System.Media.SystemSounds.Beep.Play();
                return;
            }

            ShowMedicineResult(medicine);
        }

        private Medicine? ShowSelectionDialog(List<Medicine> medicines)
        {
            using var dlg = new Form
            {
                Text = "اختر الدواء",
                Size = new Size(560, 400),
                StartPosition = FormStartPosition.CenterParent,
                RightToLeft = RightToLeft.Yes,
                RightToLeftLayout = true
            };
            var lst = new ListBox { Dock = DockStyle.Fill, Font = new Font("Arial", 12), ItemHeight = 30 };
            foreach (var m in medicines)
                lst.Items.Add($"{m.MedicineName}   ——   {m.PublicPrice:F2} ج.م   [{m.Barcode}]");
            var btn = new Button
            {
                Text = "✅ اختيار",
                Dock = DockStyle.Bottom,
                Height = 48,
                Font = new Font("Arial", 12, FontStyle.Bold),
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (s, e) => dlg.DialogResult = DialogResult.OK;
            dlg.Controls.Add(lst);
            dlg.Controls.Add(btn);
            if (dlg.ShowDialog() == DialogResult.OK && lst.SelectedIndex >= 0)
                return medicines[lst.SelectedIndex];
            return null;
        }

        private void ShowMedicineResult(Medicine medicine)
        {
            _currentMedicine = medicine;
            pnlResult.Visible = true;
            lblFoundName.Text = medicine.MedicineName;
            lblFoundName.ForeColor = Color.FromArgb(39, 174, 96);

            // سعر الجمهور
            lblFoundPrice.Text = $"💰 سعر الجمهور:   {medicine.PublicPrice:F2} ج.م";

            // إظهار سعر الصيدلي
            lblPharmPrice.Visible = true;
            lblPharmPrice.Text = $"👨‍⚕️ سعر الصيدلي:   {medicine.PharmacistPrice:F2} ج.م";

            numQty.Value = 1;
            btnAddToCart.Focus();
        }

        private void ShowNotFound()
        {
            pnlResult.Visible = true;
            lblFoundName.Text = "❌ لم يتم العثور على الدواء";
            lblFoundName.ForeColor = Color.Red;
            lblFoundPrice.Text = "";
            _currentMedicine = null;
        }

        private void ClearSearch()
        {
            txtBarcode.Clear();
            pnlResult.Visible = false;
            _currentMedicine = null;
        }

        // ── Discount ─────────────────────────────────────────────────
        private void SetupDiscount()
        {
            numDiscount.ValueChanged += (s, e) => UpdateTotal();
        }

        // ── Cart ─────────────────────────────────────────────────────
        private void SetupCartRowStyle()
        {
            dgvCart.RowsAdded += (s, e) =>
            {
                for (int i = e.RowIndex; i < e.RowIndex + e.RowCount && i < dgvCart.Rows.Count; i++)
                    dgvCart.Rows[i].DefaultCellStyle.BackColor =
                        i % 2 == 0 ? Color.White : Color.FromArgb(248, 250, 252);
            };
        }

        private void AddToCart()
        {
            if (_currentMedicine == null)
            { MessageHelper.ShowWarning("ابحث عن الدواء أولاً"); txtBarcode.Focus(); return; }

            int qty = (int)numQty.Value;
            var existing = _cartItems.FirstOrDefault(c => c.MedicineId == _currentMedicine.Id);

            if (existing != null)
            {
                existing.Quantity += qty;
                existing.TotalPrice = existing.Quantity * existing.UnitPrice;
            }
            else
            {
                _cartItems.Add(new CartItem
                {
                    MedicineId = _currentMedicine.Id,
                    Barcode = _currentMedicine.Barcode,
                    MedicineName = _currentMedicine.MedicineName,
                    Quantity = qty,
                    UnitPrice = _currentMedicine.PublicPrice,
                    TotalPrice = qty * _currentMedicine.PublicPrice
                });
            }

            RefreshCart();
            ClearSearch();
            txtBarcode.Focus();
        }

        private void RefreshCart()
        {
            dgvCart.Rows.Clear();
            int row = 1;
            foreach (var item in _cartItems)
            {
                dgvCart.Rows.Add(
                    item.MedicineId,
                    row++,
                    item.MedicineName,
                    item.Quantity,
                    item.UnitPrice.ToString("F2") + " ج.م",
                    item.TotalPrice.ToString("F2") + " ج.م",
                    "🗑️ حذف");
            }
            UpdateTotal();
        }

        private void DgvCart_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != dgvCart.Columns.Count - 1) return;
            int medicineId = (int)dgvCart.Rows[e.RowIndex].Cells[0].Value;
            _cartItems.RemoveAll(c => c.MedicineId == medicineId);
            RefreshCart();
        }

        private void UpdateTotal()
        {
            decimal subtotal = _cartItems.Sum(i => i.TotalPrice);
            decimal discount = numDiscount.Value;

            if (discount > subtotal && subtotal > 0)
            {
                numDiscount.Value = subtotal;
                discount = subtotal;
            }

            decimal finalTotal = Math.Max(0, subtotal - discount);

            lblTotal.Text = subtotal.ToString("F2") + " ج.م";
            lblFinalTotal.Text = finalTotal.ToString("F2") + " ج.م";

            int pieces = _cartItems.Sum(i => i.Quantity);
            lblSummary.Text = $"الأصناف: {_cartItems.Count}   |   القطع: {pieces}";

            btnCompleteSale.Enabled = _cartItems.Any();
        }

        // ── Complete Sale ─────────────────────────────────────────────
        private void BtnCompleteSale_Click(object sender, EventArgs e)
        {
            if (!_cartItems.Any()) { MessageHelper.ShowWarning("السلة فارغة!"); return; }

            decimal subtotal = _cartItems.Sum(i => i.TotalPrice);
            decimal discount = numDiscount.Value;
            decimal final = subtotal - discount;

            string discountLine = discount > 0
                ? $"\nالخصم:  {discount:F2} ج.م\n\nالصافي:  {final:F2} ج.م"
                : $"\nالإجمالي:  {subtotal:F2} ج.م";

            if (!MessageHelper.Confirm($"تأكيد إنهاء الفاتورة:{discountLine}\n\nهل تريد المتابعة؟"))
                return;

            try
            {
                var saleItems = _cartItems.Select(c => new SaleItem
                {
                    MedicineId = c.MedicineId,
                    Barcode = c.Barcode,
                    MedicineName = c.MedicineName,
                    Quantity = c.Quantity,
                    UnitPrice = c.UnitPrice,
                    TotalPrice = c.TotalPrice
                }).ToList();

                // حفظ الفاتورة في قاعدة البيانات والاحتفاظ بها في المتغير لشاشتنا الحالية
                _lastSale = _saleService.SaveSale(saleItems, SessionHelper.CurrentUser!.Id, discount);

                // طباعة الفاتورة لأول مرة تلقائياً بعد الحفظ
                PrintHelper.PrintThermalInvoice(_lastSale);

                MessageHelper.ShowSuccess($"✅ تم البيع بنجاح!\nرقم الفاتورة: {_lastSale.InvoiceNumber}");

                // تفريغ الشاشة استعداداً لعملية بيع جديدة دون مسح بيانات آخر فاتورة
                StartNewSale(clearLastSale: false);
            }
            catch (Exception ex) { MessageHelper.ShowError($"خطأ:\n{ex.Message}"); }
        }

        // تعديل: إضافة باراميتر اختياري للتحكم في تصفير الفاتورة السابقة
        private void StartNewSale(bool clearLastSale = false)
        {
            _cartItems.Clear();
            _currentMedicine = null;
            if (clearLastSale)
            {
                _lastSale = null; // يتم تصفيرها فقط في حال تم الضغط يدوياً على زر "فاتورة جديدة"
            }
            numDiscount.Value = 0;
            RefreshCart();
            ClearSearch();
            txtBarcode.Focus();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
            => SearchProduct(txtBarcode.Text.Trim());

        private void BtnAddToCart_Click(object sender, EventArgs e) => AddToCart();

        private void BtnNewSale_Click(object sender, EventArgs e)
        {
            if (_cartItems.Any() && !MessageHelper.Confirm("هل تريد إلغاء الفاتورة الحالية وبدء جديدة؟")) return;
            // هنا نمرر true لأن المستخدم اختار يدوياً بدء فاتورة جديدة كاملة وتصفير السابقة
            StartNewSale(clearLastSale: true);
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            if (_lastSale != null)
            {
                PrintHelper.PrintThermalInvoice(_lastSale);
            }
            else
            {
                MessageHelper.ShowWarning("لا توجد فاتورة سابقة للطباعة في هذه الجلسة");
            }
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            if (!MessageHelper.Confirm("هل تريد تسجيل الخروج؟")) return;
            _clockTimer.Stop();
            SessionHelper.Logout();
            new LoginForm().Show();
            this.Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _clockTimer.Stop();
            base.OnFormClosing(e);
        }

        private void txtBarcode_TextChanged(object sender, EventArgs e)
        {
        }
    }

    public class CartItem
    {
        public int MedicineId { get; set; }
        public string Barcode { get; set; } = "";
        public string MedicineName { get; set; } = "";
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }
}