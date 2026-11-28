using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoHubApp.Models
{
    [Table("ModelYear")]
    public class ModelYear
    {
        [Key]
        public int ModelyearId { get; set; }

        [Required]
        public int ModelId { get; set; }

        [Required]
        public int Year { get; set; }
    }
}


