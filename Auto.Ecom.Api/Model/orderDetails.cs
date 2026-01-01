using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto.Ecom.Api.Model
{

    [Table("orderDetails")]
    public class orderDetails
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int orderDetailId { get; set; }

        [Required]
        public int orderId { get; set; }

        [Required]
        public int productId { get; set; }

        [Required]
        public int quantity { get; set; }
    }
}
