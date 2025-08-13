using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EatMapBackend.Models
{
    public class WeatherHistory
    {
        [Key]
        public int WeatherId { get; set; }
        
        [Required]
        public DateTime Date { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string District { get; set; }
        
        [MaxLength(100)]
        public string? WeatherDescription { get; set; }
        
        [MaxLength(20)]
        public string? WeatherTemperature { get; set; }
    }
} 