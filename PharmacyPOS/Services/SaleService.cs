using Microsoft.EntityFrameworkCore;
using PharmacyPOS.Data;
using PharmacyPOS.Models;

namespace PharmacyPOS.Services
{
    public class SaleService
    {
        public string GenerateInvoiceNumber()
        {
            using var context = new AppDbContext();
            var today      = DateTime.Today;
            var countToday = context.Sales.Count(s => s.SaleDate.Date == today);
            return $"INV-{today:yyyyMMdd}-{(countToday + 1):D3}";
        }

        /// <summary>حفظ فاتورة مع دعم الخصم</summary>
        public Sale SaveSale(List<SaleItem> items, int userId, decimal discount = 0, string? notes = null)
        {
            if (items == null || !items.Any())
                throw new Exception("الفاتورة فارغة!");

            decimal totalAmount = items.Sum(i => i.TotalPrice);

            if (discount < 0)
                throw new Exception("الخصم لا يمكن أن يكون سالباً!");

            if (discount > totalAmount)
                throw new Exception("الخصم لا يمكن أن يتجاوز إجمالي الفاتورة!");

            decimal finalAmount = totalAmount - discount;

            using var context = new AppDbContext();

            var sale = new Sale
            {
                InvoiceNumber  = GenerateInvoiceNumber(),
                SaleDate       = DateTime.Now,
                TotalAmount    = totalAmount,
                DiscountAmount = discount,
                FinalAmount    = finalAmount,
                UserId         = userId,
                Notes          = notes
            };

            context.Sales.Add(sale);
            context.SaveChanges();

            foreach (var item in items)
            {
                item.SaleId = sale.Id;
                context.SaleItems.Add(item);
            }
            context.SaveChanges();

            return context.Sales
                .Include(s => s.SaleItems)
                .Include(s => s.User)
                .First(s => s.Id == sale.Id);
        }

        public List<Sale> GetTodaySales()
        {
            using var context = new AppDbContext();
            var today = DateTime.Today;
            return context.Sales
                .Include(s => s.User)
                .Include(s => s.SaleItems)
                .Where(s => s.SaleDate.Date == today)
                .OrderByDescending(s => s.SaleDate)
                .ToList();
        }

        // ─── Sales Report Methods ──────────────────────────────────

        /// <summary>جلب الفواتير بين تاريخين</summary>
        public List<Sale> GetSales(DateTime from, DateTime to)
        {
            using var context = new AppDbContext();
            var toEnd = to.Date.AddDays(1).AddTicks(-1);
            return context.Sales
                .Include(s => s.User)
                .Include(s => s.SaleItems)
                .Where(s => s.SaleDate >= from.Date && s.SaleDate <= toEnd)
                .OrderByDescending(s => s.SaleDate)
                .ToList();
        }

        /// <summary>إجمالي المبيعات (FinalAmount) بين تاريخين</summary>
        public decimal GetTotalSales(DateTime from, DateTime to)
        {
            using var context = new AppDbContext();
            var toEnd = to.Date.AddDays(1).AddTicks(-1);
            return context.Sales
                .Where(s => s.SaleDate >= from.Date && s.SaleDate <= toEnd)
                .Sum(s => (decimal?)s.FinalAmount) ?? 0;
        }

        /// <summary>إجمالي الخصومات بين تاريخين</summary>
        public decimal GetTotalDiscounts(DateTime from, DateTime to)
        {
            using var context = new AppDbContext();
            var toEnd = to.Date.AddDays(1).AddTicks(-1);
            return context.Sales
                .Where(s => s.SaleDate >= from.Date && s.SaleDate <= toEnd)
                .Sum(s => (decimal?)s.DiscountAmount) ?? 0;
        }
    }
}
