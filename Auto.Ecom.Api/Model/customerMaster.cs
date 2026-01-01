using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto.Ecom.Api.Model
{
    [Table("customerMaster")]
    public class customerMaster
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int custId { get; set; }

        [Required, StringLength(50, MinimumLength = 1)]
        public string customerName { get; set; } = string.Empty;

        // Mobile: required, exactly 10 digits
        [Required]
        [StringLength(10, MinimumLength = 10)]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Mobile number must be exactly 10 digits.")]
        public string mobileNo { get; set; } = string.Empty;

        // Email: required, must be a valid email address, max length 50
        [Required]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        [StringLength(50, MinimumLength = 5)]
        public string email { get; set; } = string.Empty;

        [Required, StringLength(50, MinimumLength = 1)]
        public string city { get; set; } = string.Empty;

        [Required, StringLength(50, MinimumLength = 1)]
        public string address { get; set; } = string.Empty;

        // Pin code: required, exactly 6 digits
        [Required]
        [StringLength(6, MinimumLength = 6)]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Pin code must be exactly 6 digits.")]
        public string pinCode { get; set; } = string.Empty;
    }
}
