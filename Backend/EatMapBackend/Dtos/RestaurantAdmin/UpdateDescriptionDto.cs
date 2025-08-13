using System.ComponentModel.DataAnnotations;

namespace EatMapBackend.Dtos.RestaurantAdmin {
    public class UpdateDescriptionDto {
        [Required]
        [StringLength(500)]
        public string Description { get; set; }
    }
}
