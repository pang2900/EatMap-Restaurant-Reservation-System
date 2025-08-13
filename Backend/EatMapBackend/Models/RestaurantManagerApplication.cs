using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EatMapBackend.Models
{
    public class RestaurantManagerApplication
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ApplicationId { get; set; }

        [Required]
        public int MemberId { get; set; }

        [Required]
        [StringLength(100)]
        public required string RestaurantName { get; set; }

        [Required]
        [StringLength(150)]
        public required string Address { get; set; }

        [Required]
        [StringLength(20)]
        public required string Phone { get; set; }

        [StringLength(20)]
        public string? NormalizedPhone { get; set; }

        [Required]
        [StringLength(10)]
        public required string Status { get; set; } = "Pending"; // "Pending", "Approved", "Rejected"

        [Required]
        public DateTime SubmittedAt { get; set; } = DateTime.Now;

        public int? ReviewedBy { get; set; } // MemberId of the admin who reviewed it

        public DateTime? ReviewedAt { get; set; }

        [StringLength(500)]
        public string? RejectReason { get; set; }

        [ForeignKey("MemberId")]
        public virtual Member? Member { get; set; }
    }
}
