using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PharmacyPOS.Models
{
    public class SaleItem
    {
        public int Id { get; set; }
        public int SaleId { get; set; }
        public int MedicineId { get; set; }

        [Required, MaxLength(200)]
        public string MedicineName { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Barcode { get; set; } = string.Empty;

        public int Quantity { get; set; } = 1;

        [Column(TypeName = "decimal(10,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalPrice { get; set; }

        public virtual Sale Sale { get; set; } = null!;
        public virtual Medicine Medicine { get; set; } = null!;
    }
}
