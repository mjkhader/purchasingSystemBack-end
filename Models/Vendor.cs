using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace PurchasingSystemAPI.Models
{
    public class Vendor
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int VendorId { get; set; }
        public string VendorAName { get; set; } = string.Empty; // Arabic name
        public string VendorEName { get; set; } = string.Empty; // English name

        // Navigation property this for releshinship
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
