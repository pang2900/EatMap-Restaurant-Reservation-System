using EatMapBackend.Dtos;
using EatMapBackend.Dtos.Customer;
using EatMapBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EatMapBackend.Controllers.Customer {
    [Route("api/customer/restaurants")]
    [ApiController]
    [AllowAnonymous]
    public class CustomerRestaurantController : ControllerBase {
        private readonly EatMapV2Context _context;

        public CustomerRestaurantController(EatMapV2Context context) {
            _context = context;
        }

        // GET: api/customer/restaurants
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerRestaurantDTO>>> GetRestaurants() {
            var restaurant = await _context.Restaurants
                .AsNoTracking()
                .AsSplitQuery()
                .Where(r => r.IsActive == "啟用")
                .OrderByDescending(r => r.Comments.Count *
                    (r.Comments.Select(c => (double?)c.EnvironmentStar).Average() ?? 0))
                .Select(r => new CustomerRestaurantDTO {
                    RestaurantId = r.RestaurantId,
                    Name = r.Name,
                    Address = r.Address,
                    Phone = r.Phone,
                    AverageCost = r.PriceRange,
                    SumOfRatings = Math.Round(
                        r.Comments.Select(c => (double?)c.EnvironmentStar).Average() ?? 0,
                        1
                    ),
                    ServiceMode = r.ServiceMode,
                    Categories = r.RestaurantCategoryMaps.Select(rc => rc.Category.CategoryName).ToList(),
                    ImageUrl = r.RestaurantPhotos
                        .Where(p => p.IsPrimary)
                        .Select(p => p.PhotoUrl)
                        .FirstOrDefault() ?? ""
                })
                .Take(10)
                .ToListAsync();

            return restaurant;
        }

        // GET: api/CustomerRestaurant/Categories
        [HttpGet("Categories")]
        public async Task<ActionResult<IEnumerable<string>>> GetCategories() {
            var categories = await _context.Categories
                .Select(c => c.CategoryName)
                .ToListAsync();
            return categories;
        }

        // GET: api/customer/restaurants/:id
        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerRestaurantDTO>> GetRestaurant(int id) {

            var r = await _context.Restaurants
                .FirstOrDefaultAsync(r => r.RestaurantId == id);

            if (r == null) return NotFound();

            var categories = await _context.RestaurantCategoryMaps
                .Where(rc => rc.RestaurantId == r.RestaurantId)
                .Join(_context.Categories,
                      rc => rc.CategoryId,
                      c => c.CategoryId,
                      (rc, c) => c.CategoryName)
                .ToListAsync();

            var imageUrl = await _context.RestaurantPhotos
                .Where(rp => rp.RestaurantId == r.RestaurantId && rp.IsPrimary)
                .Select(rp => rp.PhotoUrl)
                .FirstOrDefaultAsync();

            var otherImageUrls = await _context.RestaurantPhotos
                .Where(rp => rp.RestaurantId == r.RestaurantId && !rp.IsPrimary)
                .Select(rp => rp.PhotoUrl)
                .ToListAsync();

            var openHoursList = await _context.RestaurantHours
                .Where(oh => oh.RestaurantId == r.RestaurantId)
                .ToListAsync();

            string[] WeekDayName = {
                "星期日", "星期一", "星期二", "星期三", "星期四", "星期五", "星期六"
            };

            var openHours = openHoursList
                .GroupBy(oh => oh.WeekDay)
                .ToDictionary(
                    g => WeekDayName[g.Key % 7],
                    g => g.Where(rh => rh.OpenTime != rh.CloseTime)
                    .Select(oh => new HourSlotDto {
                        OpenTime = oh.OpenTime.ToString("HH:mm"),
                        CloseTime = oh.CloseTime.ToString("HH:mm")
                    }).ToList()
                );

            var commentCount = await _context.Comments
                .Where(c => c.RestaurantId == r.RestaurantId)
                .CountAsync();

            var description = await _context.RestaurantDescriptions
                .Where(rd => rd.RestaurantId == r.RestaurantId)
                .Select(rd => rd.DescriptionText)
                .FirstOrDefaultAsync();

            var policies = await _context.RestaurantPolicyMaps
                .Where(rp => rp.RestaurantId == r.RestaurantId)
                .Join(_context.Policies,
                      rp => rp.PolicyId,
                      p => p.PolicyId,
                      (rp, p) => new RestaurantPolicyDto {
                          PolicyName = p.PolicyName,
                          PolicyDescription = p.PolicyDescription,
                          PolicyPhoto = p.PolicyPhoto ?? ""
                      })
                .ToListAsync();

            var sumOfRatings = Math.Round(
                 await _context.Comments
                     .Where(s => s.RestaurantId == r.RestaurantId)
                     .Select(s => (double?)s.EnvironmentStar)
                     .AverageAsync() ?? 0,
                 1
             );

            var restaurantDto = new CustomerRestaurantDTO {
                RestaurantId = r.RestaurantId,
                Name = r.Name,
                Address = r.Address,
                Phone = r.Phone,
                AverageCost = r.PriceRange,
                ServiceMode = r.ServiceMode,
                SumOfRatings = sumOfRatings,
                CommentCount = commentCount,
                Categories = categories,
                ImageUrl = imageUrl ?? "",
                OtherImageUrls = otherImageUrls ?? new List<string>(),
                OpenHours = openHours,
                Description = description ?? "",
                Policies = policies
            };

            return Ok(restaurantDto);
        }
    }
}