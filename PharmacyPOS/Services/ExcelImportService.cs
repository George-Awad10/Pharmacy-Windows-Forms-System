using ClosedXML.Excel;
using PharmacyPOS.Data;
using PharmacyPOS.Models;

namespace PharmacyPOS.Services
{
    public class ExcelImportResult
    {
        public int AddedCount   { get; set; }
        public int UpdatedCount { get; set; }
        public int SkippedCount { get; set; }
        public List<string> Errors { get; set; } = new();
    }

    public class ExcelImportService
    {
        public ExcelImportResult ImportFromExcel(string filePath)
        {
            var result = new ExcelImportResult();

            using var workbook  = new XLWorkbook(filePath);
            var worksheet = workbook.Worksheet(1);
            var usedRange = worksheet.RangeUsed();

            if (usedRange == null)
            {
                result.Errors.Add("الملف فارغ أو لا يحتوي بيانات");
                return result;
            }

            var rows = usedRange.RowsUsed().Skip(1);

            using var context = new AppDbContext();

            foreach (var row in rows)
            {
                try
                {
                    var barcode  = row.Cell(1).GetString().Trim();
                    var name     = row.Cell(2).GetString().Trim();
                    var priceStr = row.Cell(3).GetString().Trim();

                    if (string.IsNullOrEmpty(barcode) || string.IsNullOrEmpty(name))
                    {
                        result.SkippedCount++;
                        continue;
                    }

                    priceStr = priceStr.Replace(",", ".");
                    if (!decimal.TryParse(priceStr,
                            System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture,
                            out decimal publicPrice))
                    {
                        try { publicPrice = (decimal)row.Cell(3).GetDouble(); }
                        catch
                        {
                            result.Errors.Add($"سعر غير صحيح في الصف {row.RowNumber()}: '{priceStr}'");
                            result.SkippedCount++;
                            continue;
                        }
                    }

                    var existing = context.Medicines.FirstOrDefault(m => m.Barcode == barcode);

                    if (existing != null)
                    {
                        existing.PublicPrice = publicPrice;
                        existing.UpdatedAt   = DateTime.Now;
                        result.UpdatedCount++;
                    }
                    else
                    {
                        context.Medicines.Add(new Medicine
                        {
                            Barcode         = barcode,
                            MedicineName    = name,
                            PublicPrice     = publicPrice,
                            PharmacistPrice = 0,
                            PurchasePrice   = 0,
                            IsActive        = true,
                            CreatedAt       = DateTime.Now,
                            UpdatedAt       = DateTime.Now
                        });
                        result.AddedCount++;
                    }
                }
                catch (Exception ex)
                {
                    result.Errors.Add($"خطأ في الصف {row.RowNumber()}: {ex.Message}");
                }
            }

            context.SaveChanges();
            return result;
        }
    }
}
