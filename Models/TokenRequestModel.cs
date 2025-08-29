using System.ComponentModel.DataAnnotations;

namespace PurchasingSystemAPI.Models
{
    public class TokenRequestModel
    {
        [Required]
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
