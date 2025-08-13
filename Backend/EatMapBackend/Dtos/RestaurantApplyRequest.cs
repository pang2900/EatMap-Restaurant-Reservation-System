using System.ComponentModel.DataAnnotations;

namespace EatMapBackend.Dtos
{
    public class RestaurantApplyRequest
    {
        [Required(ErrorMessage = "餐廳名稱為必填。")]
        [StringLength(100, ErrorMessage = "餐廳名稱長度不能超過100個字元。")]
        public required string RestaurantName { get; set; }

        [Required(ErrorMessage = "地址為必填。")]
        [StringLength(150, ErrorMessage = "地址長度不能超過150個字元。")]
        public required string Address { get; set; }

        [Required(ErrorMessage = "電話為必填。")]
        [StringLength(20, ErrorMessage = "電話長度不能超過20個字元。")]
        public required string Phone { get; set; }
    }
}
