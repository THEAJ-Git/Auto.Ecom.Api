using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auto.Ecom.Api.Model
{
    [Table("orderMaster")]
    public class orderMaster
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int orderId { get; set; }

        [Required]
        public int customerId { get; set; }

        [Required]
        public DateTime orderDate { get; set; }

        [Required]
        public double totalAmount { get; set; }

        [Required, StringLength(50, MinimumLength = 1)]
        public string paymentNaration { get; set; } = string.Empty;
    }
}
