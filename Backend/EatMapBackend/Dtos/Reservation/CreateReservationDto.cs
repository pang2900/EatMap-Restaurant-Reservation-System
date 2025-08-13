using System.ComponentModel.DataAnnotations;

namespace EatMapBackend.Dtos.Reservation
{
    public class CreateReservationDto
    {
        [Required]
        public int RestaurantId { get; set; }
        
        [Required]
        public DateTime ReservationTime { get; set; }
        
        [Required]
        [Range(1, 20)]
        public int PartySize { get; set; }
        
        public string? SpecialRequests { get; set; }

        // 新增的日期時間欄位 - 支援字串格式輸入
        [Required]
        public string ReservationDate { get; set; } // YYYY-MM-DD 格式
        
        [Required]
        public string ReservationTimeString { get; set; } // HH:mm 格式

        public string? ContactPhone { get; set; }
    }
}