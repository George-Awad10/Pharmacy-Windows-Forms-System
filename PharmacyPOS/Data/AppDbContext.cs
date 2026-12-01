using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PharmacyPOS.Models;

namespace PharmacyPOS.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User>     Users     { get; set; }
        public DbSet<Medicine> Medicines { get; set; }
        public DbSet<Sale>     Sales     { get; set; }
        public DbSet<SaleItem> SaleItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var config = new ConfigurationBuilder()
                    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: false)
                    .Build();

                var connectionString = config.GetConnectionString("DefaultConnection")
                    ?? throw new Exception("Connection string not found");

                optionsBuilder.UseSqlServer(connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Username).IsUnique();
                entity.Property(u => u.IsActive).HasDefaultValue(true);
                entity.Property(u => u.CreatedAt).HasDefaultValueSql("GETDATE()");
            });

            modelBuilder.Entity<Medicine>(entity =>
            {
                entity.HasIndex(m => m.Barcode).IsUnique();
                entity.HasIndex(m => m.MedicineName);
                entity.Property(m => m.IsActive).HasDefaultValue(true);
                entity.Property(m => m.CreatedAt).HasDefaultValueSql("GETDATE()");
                entity.Property(m => m.UpdatedAt).HasDefaultValueSql("GETDATE()");
            });

            modelBuilder.Entity<Sale>(entity =>
            {
                entity.HasIndex(s => s.InvoiceNumber).IsUnique();
                entity.HasIndex(s => s.SaleDate);
                entity.Property(s => s.DiscountAmount).HasDefaultValue(0m);
                entity.Property(s => s.FinalAmount).HasDefaultValue(0m);
                entity.HasOne(s => s.User)
                      .WithMany(u => u.Sales)
                      .HasForeignKey(s => s.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<SaleItem>(entity =>
            {
                entity.HasOne(si => si.Sale)
                      .WithMany(s => s.SaleItems)
                      .HasForeignKey(si => si.SaleId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(si => si.Medicine)
                      .WithMany(m => m.SaleItems)
                      .HasForeignKey(si => si.MedicineId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
