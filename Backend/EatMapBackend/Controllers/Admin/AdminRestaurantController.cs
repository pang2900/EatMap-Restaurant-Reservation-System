// Controllers/AdminRestaurantController.cs
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EatMapBackend.Models;
using EatMapBackend.Dtos;
// We are removing the ILogger and related using statements
// using Microsoft.Extensions.Logging; 
using System.Text.RegularExpressions;
using EatMapBackend.Dtos.Admin;

namespace EatMapBackend.Controllers.Admin
{
    [Route("api/admin/restaurants")]
    [ApiController]
    public class AdminRestaurantController : ControllerBase
    {
        private readonly EatMapV2Context _context;
        // private readonly ILogger<AdminRestaurantController> _logger;

        public AdminRestaurantController(EatMapV2Context context) //, ILogger<AdminRestaurantController> logger)
        {
            _context = context;
            // _logger = logger;
        }

        private int? GetMemberIdFromToken()
        {
            var id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(id, out var mid) ? mid : (int?)null;
        }

        private bool IsSystemAdmin() =>
            User.IsInRole("admin") || User.IsInRole("SystemAdmin");

        private async Task<bool> IsRestaurantOwner(int restaurantId)
        {
            if (IsSystemAdmin()) return true;
            var memberId = GetMemberIdFromToken();
            return memberId.HasValue &&
                   await _context.RestaurantStaff.AnyAsync(rs =>
                       rs.MemberId == memberId && rs.RestaurantId == restaurantId && rs.StaffRoleId == 1);
        }

        private string ConvertPriceRangeIntToString(int? priceRange)
        {
            // The value from frontend should be between 1 and 3.
            // We clamp it here as a safeguard.
            int valueToConvert = priceRange.HasValue ? priceRange.Value : 1;
            int clampedValue = Math.Max(1, Math.Min(valueToConvert, 3));
            return new string('$', clampedValue);
        }

        [HttpGet("my-restaurant")]
        [Authorize(Roles = "restaurantowner")]
        public async Task<ActionResult<RestaurantDTO>> GetMyRestaurant()
        {
            var userId = GetMemberIdFromToken();
            // _logger.LogInformation("Attempting to get restaurant for UserID: {UserId}", userId);

            if (!userId.HasValue)
            {
                // _logger.LogWarning("GetMyRestaurant - Unauthorized access attempt with invalid token.");
                return Unauthorized("Invalid token");
            }

            var restaurantId = await _context.GetManagerRestaurantIdAsync(userId.Value);
            // _logger.LogInformation("GetManagerRestaurantIdAsync returned RestaurantID: {RestaurantId} for UserID: {UserId}", restaurantId, userId.Value);

            if (restaurantId == null)
            {
                // _logger.LogWarning("No restaurant found for UserID: {UserId}", userId.Value);
                return NotFound("No restaurant assigned to this owner.");
            }

            var restaurant = await _context.Restaurants
                .Where(r => r.RestaurantId == restaurantId.Value)
                .Select(r => new RestaurantDTO
                {
                    RestaurantId = r.RestaurantId,
                    Name = r.Name,
                    Address = r.Address,
                    Phone = r.Phone,
                    ServiceMode = r.ServiceMode,
                    PriceRange = !string.IsNullOrEmpty(r.PriceRange) ? Math.Min(r.PriceRange.Length, 3) : 1, // Convert '$' string to number, cap at 3, default to 1
                    IsPublished = (r.IsActive == "啟用") // 假設 "啟用" 代表 IsPublished
                })
                .FirstOrDefaultAsync();

            if (restaurant == null)
            {
                // _logger.LogWarning("Restaurant with ID: {RestaurantId} not found in Restaurants table, although it was found for UserID: {UserId}", restaurantId.Value, userId.Value);
                return NotFound();
            }

            // _logger.LogInformation("Successfully found restaurant '{RestaurantName}' for UserID: {UserId}", restaurant.Name, userId.Value);
            return Ok(restaurant);
        }

        /* ---------- GET: api/admin/restaurants ---------- */
        [HttpGet]
        [Authorize(Roles = "admin,SystemAdmin")]
        public async Task<ActionResult<PagedResult<RestaurantDTO>>> GetRestaurants(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? name = null,
            [FromQuery] string? status = null)
        {
            var query = _context.Restaurants
                .Include(r => r.RestaurantHours)
                .Include(r => r.Comments)
                .Include(r => r.RestaurantCategoryMaps)
                    .ThenInclude(rcm => rcm.Category)
                .Include(r => r.RestaurantPhotos)
                .Include(r => r.RestaurantDescriptions)
                .AsQueryable();

            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(r => r.Name.Contains(name));
            }

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(r => r.IsActive == status);
            }

            var totalCount = await query.CountAsync();
            var restaurants = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new RestaurantDTO
                {
                    RestaurantId = r.RestaurantId,
                    Name = r.Name,
                    Address = r.Address,
                    Phone = r.Phone,
                    OpeningHours = r.RestaurantHours.Any() ? string.Join(", ", r.RestaurantHours.Select(h => $"{h.WeekDay}: {h.OpenTime}-{h.CloseTime}")) : "N/A",
                    AverageCost = r.PriceRange,
                    Star = r.Comments.Any() ? (r.Comments.Average(c => (c.FoodStar ?? 0) + (c.ServiceStar ?? 0) + (c.EnvironmentStar ?? 0)) / 3.0) : 0,
                    CommentCount = r.Comments.Count(),
                    Categories = r.RestaurantCategoryMaps.Select(rcm => rcm.Category.CategoryName).ToList(),
                    ImageUrl = r.RestaurantPhotos.Select(p => p.PhotoUrl).FirstOrDefault() ?? "",
                    Description = r.RestaurantDescriptions.Select(d => d.DescriptionText).FirstOrDefault() ?? ""
                })
                .ToListAsync();

            var pagedResult = new PagedResult<RestaurantDTO>(restaurants, totalCount, page, pageSize);
            return Ok(pagedResult);
        }

        /* ---------- POST: api/admin/restaurants ---------- */

        [HttpPost]
        [Authorize(Roles = "admin,SystemAdmin")]
        public async Task<ActionResult<Models.Restaurant>> PostRestaurant(Models.Restaurant restaurant)
        {
            _context.Restaurants.Add(restaurant);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetRestaurant",
                new { controller = "CustomerRestaurant", id = restaurant.RestaurantId }, restaurant);
        }

        /* ---------- PUT: api/admin/restaurants/{id} ---------- */

        [HttpPut("{id}")]
        [Authorize(Roles = "admin,SystemAdmin,restaurantowner")]
        public async Task<IActionResult> PutRestaurant(int id, UpdateRestaurantSettingsDto restaurantDto)
        {
            if (id != restaurantDto.RestaurantId) return BadRequest();

            if (!await IsRestaurantOwner(id))
                return StatusCode(403, "You do not have permission to update this restaurant.");
            
            var restaurantToUpdate = await _context.Restaurants.FindAsync(id);
            if (restaurantToUpdate == null)
            {
                return NotFound();
            }

            // Map DTO to entity
            restaurantToUpdate.Name = restaurantDto.Name;
            restaurantToUpdate.Address = restaurantDto.Address;
            restaurantToUpdate.Phone = restaurantDto.Phone;
            restaurantToUpdate.ServiceMode = restaurantDto.ServiceMode;
            restaurantToUpdate.PriceRange = ConvertPriceRangeIntToString(restaurantDto.PriceRange);
            restaurantToUpdate.IsActive = restaurantDto.IsPublished ? "啟用" : "停用";

            _context.Entry(restaurantToUpdate).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RestaurantExists(id)) return NotFound();
                throw;
            }

            return NoContent();
        }

        /* ---------- DELETE: api/admin/restaurants/{id} ---------- */

        [HttpDelete("{id}")]
        [Authorize(Roles = "admin,SystemAdmin")]
        public async Task<IActionResult> DeleteRestaurant(int id)
        {
            var r = await _context.Restaurants.FindAsync(id);
            if (r is null) return NotFound();

            _context.Restaurants.Remove(r);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        /* ---------- Toggle Visibility (PUT) ---------- */

        [HttpPut("my-restaurant/{restaurantId}/visibility")]
        [Authorize(Roles = "admin,SystemAdmin,restaurantowner")]
        public async Task<ActionResult<Result>> ToggleRestaurantVisibility(
            int restaurantId, [FromQuery] bool isVisible)
        {
            using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                var restaurant = await _context.Restaurants.FindAsync(restaurantId);
                if (restaurant is null)
                    return NotFound(Result.Fail("餐廳不存在。", 404));

                if (!await IsRestaurantOwner(restaurantId) && !IsSystemAdmin())
                    return StatusCode(403, Result.Fail("您沒有權限修改此餐廳的可見性。", 403));

                if (isVisible) restaurant.Publish();
                else restaurant.Unpublish();

                _context.Restaurants.Update(restaurant);
                await _context.SaveChangesAsync();

                await tx.CommitAsync();
                return Ok(Result.Success(
                    $"餐廳 {restaurant.Name} 已成功{(isVisible ? "上架" : "下架")}。", 200));
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return StatusCode(500, Result.Fail($"伺服器內部錯誤：{ex.Message}", 500));
            }
        }

        private bool RestaurantExists(int id) =>
            _context.Restaurants.Any(e => e.RestaurantId == id);
    }
}
