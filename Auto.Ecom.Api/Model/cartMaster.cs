using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto.Ecom.Api.Model
{
    [Table("cartMaster")]
    public class cartMaster
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int cartId { get; set; }
        [Required, MaxLength(100)]
        public int customerId { get; set; }
        [Required, MaxLength(100)]
        public int productId { get; set; }
        [Required, MaxLength(100)]
        public int quantity { get; set; }
        [Required, MaxLength(100)]
        public DateTime addDate { get; set; }
        public DateTime modifieddate { get; set; }

    }
}
