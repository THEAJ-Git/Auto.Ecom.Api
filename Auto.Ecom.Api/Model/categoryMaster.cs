using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto.Ecom.Api.Model
{
    [Table("categoryMaster")]
    public class categoryMaster
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int categoryId { get; set; }

        [Required, StringLength(100, MinimumLength = 1)]
        public string categoryName { get; set; } = string.Empty;

        [StringLength(100)]
        public string imageName { get; set; } = string.Empty;
    }
}
