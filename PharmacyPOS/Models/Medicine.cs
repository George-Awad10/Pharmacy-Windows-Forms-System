using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmacyPOS.Models
{
    public class Medicine
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Barcode { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string MedicineName { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        public decimal PublicPrice { get; set; } = 0;

        [Column(TypeName = "decimal(10,2)")]
        public decimal PharmacistPrice { get; set; } = 0;

        [Column(TypeName = "decimal(10,2)")]
        public decimal PurchasePrice { get; set; } = 0;

        [MaxLength(150)]
        public string? CompanyName { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();
    }
}
