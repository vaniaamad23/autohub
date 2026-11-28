using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoHubApp.Models
{
    [Table("Appraisal")]
    public class Appraisal
    {
        [Key]
        public int AppraisalId { get; set; }

        [Required]
        public int RequesterId { get; set; }

        [Required]
        public int VehicleId { get; set; }

        [MaxLength(16)]
        public string Source { get; set; }

        [Column(TypeName = "decimal(12,2)")]
        public decimal EstimatedValue { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal Confidence { get; set; }

        public int? AssessorId { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}


