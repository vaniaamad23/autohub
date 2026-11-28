using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoHubApp.Models
{
    [Table("Listing")]
    public class Listing
    {
        [Key]
        public int ListingId { get; set; }

        [Required]
        public int SellerId { get; set; }

        [Required]
        [MaxLength(10)]
        public string ItemType { get; set; }

        public int? VehicleId { get; set; }

        public int? PartId { get; set; }

        [Required]
        [MaxLength(160)]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(12,2)")]
        public decimal PriceDecimal { get; set; }

        [MaxLength(3)]
        public string Currency { get; set; }

        public int Quantity { get; set; }

        [MaxLength(16)]
        public string Status { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation properties
        [ForeignKey("SellerId")]
        public virtual User Seller { get; set; }
    }
}


