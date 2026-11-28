using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoHubApp.Models
{
    [Table("Order")]
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [Required]
        public int BuyerId { get; set; }

        [Required]
        public int ShippingAddressId { get; set; }

        [MaxLength(16)]
        public string OrderStatus { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal OrderTotal { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}


