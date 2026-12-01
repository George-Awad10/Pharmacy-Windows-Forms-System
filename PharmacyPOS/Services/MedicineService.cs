using PharmacyPOS.Data;
using PharmacyPOS.Models;

namespace PharmacyPOS.Services
{
    public class MedicineService
    {
        public List<Medicine> Search(string keyword)
        {
            using var context = new AppDbContext();
            var k = keyword.Trim().ToLower();
            return context.Medicines
                .Where(m => m.IsActive &&
                       (m.MedicineName.ToLower().Contains(k) || m.Barcode.Contains(k)))
                .OrderBy(m => m.MedicineName)
                .ToList();
        }

        public Medicine? GetByBarcode(string barcode)
        {
            using var context = new AppDbContext();
            return context.Medicines
                .FirstOrDefault(m => m.Barcode == barcode.Trim() && m.IsActive);
        }

        public Medicine? GetById(int id)
        {
            using var context = new AppDbContext();
            return context.Medicines.Find(id);
        }

        public List<Medicine> GetAll()
        {
            using var context = new AppDbContext();
            return context.Medicines
                .Where(m => m.IsActive)
                .OrderBy(m => m.MedicineName)
                .ToList();
        }

        public void Add(Medicine medicine)
        {
            using var context = new AppDbContext();
            if (context.Medicines.Any(m => m.Barcode == medicine.Barcode))
                throw new Exception($"الباركود '{medicine.Barcode}' موجود مسبقاً!");
            medicine.CreatedAt = DateTime.Now;
            medicine.UpdatedAt = DateTime.Now;
            medicine.IsActive  = true;
            context.Medicines.Add(medicine);
            context.SaveChanges();
        }

        public void Update(Medicine medicine)
        {
            using var context = new AppDbContext();
            var existing = context.Medicines.Find(medicine.Id)
                ?? throw new Exception("الدواء غير موجود");
            if (existing.Barcode != medicine.Barcode &&
                context.Medicines.Any(m => m.Barcode == medicine.Barcode && m.Id != medicine.Id))
                throw new Exception($"الباركود '{medicine.Barcode}' موجود مسبقاً!");
            existing.Barcode         = medicine.Barcode;
            existing.MedicineName    = medicine.MedicineName;
            existing.PublicPrice     = medicine.PublicPrice;
            existing.PharmacistPrice = medicine.PharmacistPrice;
            existing.PurchasePrice   = medicine.PurchasePrice;
            existing.CompanyName     = medicine.CompanyName;
            existing.Notes           = medicine.Notes;
            existing.UpdatedAt       = DateTime.Now;
            context.SaveChanges();
        }

        public void Delete(int id)
        {
            using var context = new AppDbContext();
            var medicine = context.Medicines.Find(id)
                ?? throw new Exception("الدواء غير موجود");
            medicine.IsActive  = false;
            medicine.UpdatedAt = DateTime.Now;
            context.SaveChanges();
        }
    }
}
