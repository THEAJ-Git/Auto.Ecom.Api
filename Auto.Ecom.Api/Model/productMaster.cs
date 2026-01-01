using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto.Ecom.Api.Model
{
    [Table("productMaster")]
    public class productMaster
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int productId { get; set; }

        [Required, StringLength(30, MinimumLength = 1)]
        public string shortName { get; set; } = string.Empty;

        [Required, StringLength(200, MinimumLength = 1)]
        public string fullName { get; set; } = string.Empty;

        [Required]
        public double price { get; set; }

        [Required, StringLength(1000, MinimumLength = 1)]
        public string description { get; set; } = string.Empty;

        [Required, StringLength(50, MinimumLength = 1)]
        public string thumbnailImage { get; set; } = string.Empty;

        [Required, StringLength(50, MinimumLength = 1)]
        public string productImage { get; set; }= string.Empty;

        [Required, StringLength(10, MinimumLength = 1)]
        public string sku { get; set; }  = string.Empty;

        [Required]
        public int childCategoryId { get; set; }
    }
}
