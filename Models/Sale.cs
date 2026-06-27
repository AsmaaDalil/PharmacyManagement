using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace PharmacyManagement.Models
{
    public class Sale
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int MedicineId { get; set; }

        [ForeignKey("MedicineId")]
        public Medicine? Medicine { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "الكمية المباعة يجب أن تكون 1 على الأقل")]
        public int QuantitySold { get; set; }

        [Required]
        public decimal TotalPrice { get; set; }

        public DateTime SaleDate { get; set; } = DateTime.Now;

        public string? CustomerName { get; set; }
    
}
}
