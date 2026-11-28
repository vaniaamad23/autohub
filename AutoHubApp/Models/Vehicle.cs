using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoHubApp.Models
{
    [Table("Vehicle")]
    public class Vehicle
    {
        [Key]
        public int VehicleId { get; set; }

        [MaxLength(32)]
        public string Vin { get; set; }

        [Required]
        public int ModelyearId { get; set; }

        public int MileageKm { get; set; }

        [MaxLength(20)]
        public string FuelType { get; set; }

        [MaxLength(20)]
        public string Transmission { get; set; }

        [MaxLength(20)]
        public string BodyType { get; set; }

        public byte ConditionGrade { get; set; }

        [Required]
        public int CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation properties
        [ForeignKey("ModelyearId")]
        public virtual ModelYear ModelYear { get; set; }
    }
}


