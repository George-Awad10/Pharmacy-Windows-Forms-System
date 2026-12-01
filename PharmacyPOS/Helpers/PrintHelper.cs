using System.Drawing;
using System.Drawing.Printing;
using Microsoft.Extensions.Configuration;
using PharmacyPOS.Models;

namespace PharmacyPOS.Helpers
{
    public static class PrintHelper
    {
        private static Sale? _saleToPrint;
        private static string _pharmacyName    = "صيدلية النور";
        private static string _pharmacyAddress = "شارع التحرير";
        private static string _pharmacyPhone   = "";

        static PrintHelper()
        {
            try
            {
                var config = new ConfigurationBuilder()
                    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: true)
                    .Build();
                _pharmacyName    = config["PharmacySettings:PharmacyName"]    ?? _pharmacyName;
                _pharmacyAddress = config["PharmacySettings:PharmacyAddress"] ?? _pharmacyAddress;
                _pharmacyPhone   = config["PharmacySettings:PharmacyPhone"]   ?? _pharmacyPhone;
            }
            catch { }
        }

        /// <summary>طباعة مع نافذة اختيار الطابعة</summary>
        public static void PrintThermalInvoice(Sale sale)
        {
            _saleToPrint = sale;
            var printDoc = new PrintDocument();
            printDoc.DefaultPageSettings.PaperSize = new PaperSize("Thermal80mm", 302, 1100);
            printDoc.DefaultPageSettings.Margins   = new Margins(10, 10, 5, 5);
            printDoc.PrintPage += PrintPage_Thermal;

            using var dlg = new PrintDialog { Document = printDoc, UseEXDialog = true };
            if (dlg.ShowDialog() == DialogResult.OK)
                printDoc.Print();
        }

        /// <summary>طباعة مباشرة بدون نافذة</summary>
        public static void PrintDirectly(Sale sale, string printerName = "")
        {
            _saleToPrint = sale;
            var printDoc = new PrintDocument();
            printDoc.DefaultPageSettings.PaperSize = new PaperSize("Thermal80mm", 302, 1100);
            printDoc.DefaultPageSettings.Margins   = new Margins(10, 10, 5, 5);
            printDoc.PrintPage += PrintPage_Thermal;
            if (!string.IsNullOrEmpty(printerName))
                printDoc.PrinterSettings.PrinterName = printerName;
            printDoc.Print();
        }

        private static void PrintPage_Thermal(object sender, PrintPageEventArgs e)
        {
            if (_saleToPrint == null) return;

            var g     = e.Graphics!;
            float x   = 5f;
            float y   = 5f;
            float w   = 280f;

            var fTitle  = new Font("Arial", 12, FontStyle.Bold);
            var fBold   = new Font("Arial", 9,  FontStyle.Bold);
            var fNormal = new Font("Arial", 8,  FontStyle.Regular);
            var fSmall  = new Font("Arial", 7,  FontStyle.Regular);
            var brush   = Brushes.Black;
            var center  = new StringFormat { Alignment = StringAlignment.Center };
            var right   = new StringFormat { Alignment = StringAlignment.Far };

            // ── Header ──
            g.DrawString(_pharmacyName, fTitle, brush, new RectangleF(x, y, w, 20), center); y += 20;
            g.DrawString(_pharmacyAddress, fSmall, brush, new RectangleF(x, y, w, 14), center); y += 14;
            if (!string.IsNullOrEmpty(_pharmacyPhone))
            {
                g.DrawString($"Tel: {_pharmacyPhone}", fSmall, brush, new RectangleF(x, y, w, 14), center);
                y += 14;
            }
            DrawDash(g, x, y, w); y += 8;

            // ── بيانات الفاتورة ──
            g.DrawString($"رقم الفاتورة: {_saleToPrint.InvoiceNumber}", fBold, brush, x, y); y += 14;
            g.DrawString($"التاريخ: {_saleToPrint.SaleDate:dd/MM/yyyy HH:mm}", fNormal, brush, x, y); y += 14;
            g.DrawString($"الكاشير: {_saleToPrint.User?.FullName ?? ""}", fNormal, brush, x, y); y += 14;
            DrawDash(g, x, y, w); y += 8;

            // ── رأس الجدول ──
            g.DrawString("الصنف",  fBold, brush, x, y);
            g.DrawString("ك",      fBold, brush, x + 155, y);
            g.DrawString("سعر",    fBold, brush, x + 180, y);
            g.DrawString("إجمالي", fBold, brush, x + 225, y);
            y += 14;
            DrawDash(g, x, y, w); y += 6;

            // ── الأصناف ──
            foreach (var item in _saleToPrint.SaleItems)
            {
                string name = item.MedicineName.Length > 22
                    ? item.MedicineName[..22] + ".."
                    : item.MedicineName;
                g.DrawString(name, fNormal, brush, x, y);
                g.DrawString(item.Quantity.ToString(), fNormal, brush, x + 155, y);
                g.DrawString(item.UnitPrice.ToString("F2"), fNormal, brush, x + 175, y);
                g.DrawString(item.TotalPrice.ToString("F2"), fNormal, brush, x + 220, y);
                y += 14;
            }

            DrawDash(g, x, y, w); y += 6;

            // ── الإجمالي ──
            g.DrawString("الإجمالي:", fBold, brush, x, y);
            g.DrawString($"{_saleToPrint.TotalAmount:F2} ج.م", fBold, brush,
                new RectangleF(x, y, w, 16), right);
            y += 18;

            // ── الخصم (يظهر فقط لو فيه خصم) ──
            if (_saleToPrint.DiscountAmount > 0)
            {
                g.DrawString("الخصم:", fNormal, brush, x, y);
                g.DrawString($"{_saleToPrint.DiscountAmount:F2} ج.م", fNormal, brush,
                    new RectangleF(x, y, w, 14), right);
                y += 16;

                DrawDash(g, x, y, w); y += 4;

                // ── الصافي ──
                g.DrawString("الصافي:", fBold, brush, x, y);
                g.DrawString($"{_saleToPrint.FinalAmount:F2} ج.م", fBold, brush,
                    new RectangleF(x, y, w, 16), right);
                y += 22;
            }
            else
            {
                y += 6;
            }

            DrawDash(g, x, y, w); y += 8;
            g.DrawString("شكراً لزيارتكم", fSmall, brush, new RectangleF(x, y, w, 14), center);

            fTitle.Dispose(); fBold.Dispose(); fNormal.Dispose(); fSmall.Dispose();
            center.Dispose(); right.Dispose();
            e.HasMorePages = false;
        }

        private static void DrawDash(Graphics g, float x, float y, float w)
        {
            using var pen = new Pen(Color.Black, 1)
                { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash };
            g.DrawLine(pen, x, y, x + w, y);
        }
    }
}
