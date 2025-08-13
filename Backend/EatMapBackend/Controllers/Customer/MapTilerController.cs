using EatMapBackend.Dtos.Customer;
using EatMapBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EatMapBackend.Controllers.Customer {
    [Route("api/customer/maptiler")]
    [ApiController]
    public class MapTilerController : ControllerBase {
        private readonly IConfiguration _config;
        private readonly EatMapV2Context _context;

        public MapTilerController(IConfiguration config, EatMapV2Context context) {
            _config = config;
            _context = context;
        }

        // GET: api/customer/maptiler/key
        [HttpGet("key")]
        [AllowAnonymous]
        public IActionResult GetMapTilerKey() {
            var key = _config["MapTiler:ApiKey"];
            if (string.IsNullOrEmpty(key)) return NotFound("API Key not configured");
            return Ok(new { apiKey = key });
        }

        // GET: api/customer/maptiler
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MapRestaurantDTO>>> GetRestaurants([FromQuery] double userLat, [FromQuery] double userLng) {

            var restaurant = _context.Restaurants
                .AsNoTracking()
                .AsSplitQuery()
                .Include(r => r.RestaurantCategoryMaps).ThenInclude(rc => rc.Category)
                .Include(r => r.RestaurantPhotos)
                .Include(r => r.Comments)
                .Where(r => r.IsActive == "啟用")
                .ToList()
                .Select(r => new MapRestaurantDTO {
                    RestaurantId = r.RestaurantId,
                    Name = r.Name,
                    Address = r.Address,
                    Latitude = (double)r.Latitude,
                    Longitude = (double)r.Longitude,
                    Phone = r.Phone,
                    AverageCost = r.PriceRange,
                    DistanceMeters = GetDistanceInMeters(userLat, userLng, (double)r.Latitude, (double)r.Longitude),
                    ServiceMode = r.ServiceMode,
                    SumOfRatings = Math.Round(
                        r.Comments.Select(c => (double?)c.EnvironmentStar).Average() ?? 0,
                        1
                    ),
                    Categories = r.RestaurantCategoryMaps.Select(r => r.Category.CategoryName).ToList(),
                    ImageUrl = r.RestaurantPhotos.Where(p => p.IsPrimary)
                    .Select(p => p.PhotoUrl)
                    .FirstOrDefault() ?? "",
                })
                .OrderBy(r => r.DistanceMeters)
                .Take(50)
                .ToList();

            return restaurant;
        }

        public static int GetDistanceInMeters(double lat1, double lon1, double lat2, double lon2) {
            const double R = 6371000.0; // 地球半徑（公尺）
            double dLat = DegreeToRadian(lat2 - lat1);
            double dLon = DegreeToRadian(lon2 - lon1);

            double a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(DegreeToRadian(lat1)) * Math.Cos(DegreeToRadian(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return (int)(R * c); // 可直接轉成整數公尺距離
        }

        private static double DegreeToRadian(double deg) {
            return deg * (Math.PI / 180);
        }
    }
}