using PharmacyPOS.Helpers;
using PharmacyPOS.Services;

namespace PharmacyPOS.Forms
{
    public partial class ExcelImportForm : Form
    {
        private readonly ExcelImportService _service = new();
        private string? _selectedFile;

        public ExcelImportForm()
        {
            InitializeComponent();
        }

        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Title  = "اختر ملف Excel",
                Filter = "Excel Files|*.xlsx;*.xls",
                CheckFileExists = true
            };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                _selectedFile    = dlg.FileName;
                txtFilePath.Text = dlg.FileName;
                btnImport.Enabled = true;
            }
        }

        private async void BtnImport_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedFile)) return;

            btnImport.Enabled = false;
            btnImport.Text    = "⏳ جاري الاستيراد...";
            lblStatus.Text    = "جاري معالجة الملف...";
            lblStatus.ForeColor = Color.FromArgb(52, 152, 219);
            rtbLog.Clear();

            try
            {
                var result = await Task.Run(() => _service.ImportFromExcel(_selectedFile));

                rtbLog.AppendText($"✅ تمت الإضافة:   {result.AddedCount} دواء\r\n");
                rtbLog.AppendText($"✏️  تم التحديث:   {result.UpdatedCount} دواء\r\n");
                rtbLog.AppendText($"⏭️  تم التخطي:    {result.SkippedCount} صف\r\n");

                if (result.Errors.Any())
                {
                    rtbLog.AppendText("\r\n⚠️ أخطاء:\r\n");
                    foreach (var err in result.Errors)
                        rtbLog.AppendText($"  - {err}\r\n");
                }

                lblStatus.Text      = $"اكتمل الاستيراد — مضاف: {result.AddedCount} | محدَّث: {result.UpdatedCount}";
                lblStatus.ForeColor = Color.FromArgb(39, 174, 96);
            }
            catch (Exception ex)
            {
                lblStatus.Text      = $"❌ فشل الاستيراد: {ex.Message}";
                lblStatus.ForeColor = Color.Red;
            }
            finally
            {
                btnImport.Enabled = true;
                btnImport.Text    = "📥 استيراد";
            }
        }
    }
}
