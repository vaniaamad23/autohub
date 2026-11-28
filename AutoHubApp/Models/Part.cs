using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoHubApp.Models
{
    [Table("Part")]
    public class Part
    {
        [Key]
        public int PartId { get; set; }

        [Required]
        [MaxLength(64)]
        public string Sku { get; set; }

        [Required]
        [MaxLength(120)]
        public string Name { get; set; }

        [MaxLength(80)]
        public string Brand { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public int CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}


