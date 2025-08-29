using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace PurchasingSystemAPI.Models
{
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProdId { get; set; }
        [Required]
        [MaxLength(500)]
        public string ProdArabicName { get; set; }
        [Required]
        [MaxLength(500)]
        public string ProdEnglishName { get; set; }
        [Required]
        public string Status { get; set; }

        // Foreign Key
        public int VendorId { get; set; }
        public Vendor Vendor { get; set; }
    }
}
