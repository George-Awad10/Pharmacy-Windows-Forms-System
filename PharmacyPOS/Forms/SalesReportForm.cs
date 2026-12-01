using PharmacyPOS.Helpers;
using PharmacyPOS.Services;

namespace PharmacyPOS.Forms
{
    public partial class SalesReportForm : Form
    {
        private readonly SaleService _saleService = new();

        public SalesReportForm()
        {
            InitializeComponent();
            SetupDefaults();

        }

        private void SetupDefaults()
        {
            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today;
        }

        private void BtnSearch_Click(object sender, EventArgs e)
            => LoadReport(dtpFrom.Value, dtpTo.Value);

        private void BtnToday_Click(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today;
            LoadReport(DateTime.Today, DateTime.Today);
        }

        private void BtnThisMonth_Click(object sender, EventArgs e)
        {
            var firstDay = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var lastDay = firstDay.AddMonths(1).AddDays(-1);
            dtpFrom.Value = firstDay;
            dtpTo.Value = lastDay;
            LoadReport(firstDay, lastDay);
        }

        private void LoadReport(DateTime from, DateTime to)
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                var sales = _saleService.GetSales(from, to);

                dgvSales.Rows.Clear();
                foreach (var sale in sales)
                {
                    dgvSales.Rows.Add(
                        sale.InvoiceNumber,
                        sale.SaleDate.ToString("dd/MM/yyyy HH:mm"),
                        sale.User?.FullName ?? "",
                        sale.TotalAmount.ToString("F2"),
                        sale.DiscountAmount > 0 ? sale.DiscountAmount.ToString("F2") : "-",
                        sale.FinalAmount.ToString("F2")
                    );
                }

                // إحصائيات
                decimal totalSales = _saleService.GetTotalSales(from, to);
                decimal totalDiscounts = _saleService.GetTotalDiscounts(from, to);
                decimal netSales = totalSales;

                lblInvoiceCount.Text = $"عدد الفواتير: {sales.Count}";
                lblTotalSales.Text = $"إجمالي المبيعات: {totalSales:F2} ج.م";
                lblTotalDiscounts.Text = $"إجمالي الخصومات: {totalDiscounts:F2} ج.م";
                lblNetSales.Text = $"صافي المبيعات: {netSales:F2} ج.م";
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError($"خطأ أثناء تحميل التقرير:\n{ex.Message}");
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void dgvSales_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pnlDates_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
