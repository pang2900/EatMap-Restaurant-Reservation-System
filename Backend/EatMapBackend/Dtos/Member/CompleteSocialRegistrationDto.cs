using System.ComponentModel.DataAnnotations;

namespace EatMapBackend.Dtos.Member
{
    public class CompleteSocialRegistrationDto
    {
        [Required]
        [Phone]
        public string PhoneNumber { get; set; }

        [Required]
        [StringLength(6, MinimumLength = 6)]
        public string Code { get; set; }

        [Required]
        [StringLength(50)]
        public string Nickname { get; set; }
    }
}
