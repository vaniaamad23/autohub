using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoHubApp.Models
{
    [Table("User")]
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [MaxLength(256)]
        public string Email { get; set; }

        [Required]
        [MaxLength(64)]
        public byte[] PasswordHash { get; set; }

        [Required]
        [MaxLength(120)]
        public string FullName { get; set; }

        [MaxLength(32)]
        public string Phone { get; set; }

        public DateTime CreatedAt { get; set; }

        [MaxLength(16)]
        public string Status { get; set; }
    }
}


