using System.ComponentModel.DataAnnotations;

namespace PharmacyManagement.Models
{
    public class Medicine
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم الدواء مطلوب")]
        public string Name { get; set; }

        [Required(ErrorMessage = "الشركة المصنعة مطلوبة")]
        public string Manufacturer { get; set; }

        [Required(ErrorMessage = "السعر مطلوب")]
        [Range(0.01, double.MaxValue, ErrorMessage = "السعر يجب أن يكون أكبر من 0")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "الكمية مطلوبة")]
        [Range(0, int.MaxValue, ErrorMessage = "الكمية لا يمكن أن تكون سالبة")]
        public int StockQuantity { get; set; }

        [Required(ErrorMessage = "تاريخ انتهاء الصلاحية مطلوب")]
        [DataType(DataType.Date)]
        public DateTime ExpiryDate { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}

