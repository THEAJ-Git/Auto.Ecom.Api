using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto.Ecom.Api.Model
{
   

    [Table("childCategoryMaster")]
    public class childCategoryMaster
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int childCategoryId { get; set; }

        [Required, StringLength(100, MinimumLength = 1)]
        public string childCategoryName { get; set; } = string.Empty;

        [Required]
        public int categoryId { get; set; }
    }
}
