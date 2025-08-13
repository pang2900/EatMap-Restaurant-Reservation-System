using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EatMapBackend.Models
{
    public class VerificationCode
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Target { get; set; } = string.Empty; // Phone number or Email address

        [Required]
        [StringLength(10)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Type { get; set; } = string.Empty; // e.g., "Register", "PasswordReset", "PhoneVerification"

        public DateTime CreatedDate { get; set; }

        public DateTime ExpireDate { get; set; }

        public bool IsUsed { get; set; }
    }
}