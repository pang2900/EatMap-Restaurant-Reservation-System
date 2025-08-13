// Controllers/Old/MemberRestaurantController.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EatMapBackend.Models;
using EatMapBackend.Dtos;

namespace EatMapBackend.Controllers.Old
{
    [Route("api/member/restaurants")]
    [ApiController]
    [Obsolete("This controller is obsolete. Use CustomerRestaurantController instead.")]
    public class MemberRestaurantController : ControllerBase
    {
        private readonly EatMapV2Context _context;

        public MemberRestaurantController(EatMapV2Context context)
        {
            _context = context;
        }

        private int? GetMemberIdFromToken()
        {
            var id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(id, out var mid) ? mid : (int?)null;
        }

        /* ---------- GET: api/member/restaurants/MyRestaurants ---------- */

        [HttpGet("MyRestaurants")]
        [Authorize(Roles = "restaurantowner")]
        public async Task<ActionResult<IEnumerable<RestaurantDTO>>> GetMyRestaurants()
        {
            var memberId = GetMemberIdFromToken();
            if (!memberId.HasValue) return Unauthorized("Invalid Member ID.");

            var ownedIds = await _context.RestaurantStaff
                .Where(rs => rs.MemberId == memberId && rs.StaffRoleId == 1)
                .Select(rs => rs.RestaurantId)
                .ToListAsync();

            if (!ownedIds.Any())
                return NotFound(new { message = "You do not manage any restaurants." });

            var result = await _context.Restaurants
                .Include(r => r.RestaurantCategoryMaps).ThenInclude(rc => rc.Category)
                .Include(r => r.RestaurantPhotos)
                .Include(r => r.Comments)
                .Where(r => ownedIds.Contains(r.RestaurantId))
                .Select(r => new RestaurantDTO
                {
                    RestaurantId = r.RestaurantId,
                    Name = r.Name,
                    Address = r.Address,
                    Phone = r.Phone,
                    AverageCost = r.PriceRange,
                    Star = r.Comments.Any() ? (r.Comments.Average(c => (c.FoodStar ?? 0) + (c.ServiceStar ?? 0) + (c.EnvironmentStar ?? 0)) / 3.0) : 0,
                    CommentCount = r.Comments.Count(),
                    Categories = r.RestaurantCategoryMaps
                                    .Select(rc => rc.Category.CategoryName).ToList(),
                    ImageUrl = r.RestaurantPhotos.Where(p => p.IsPrimary)
                                                     .Select(p => p.PhotoUrl)
                                                     .FirstOrDefault() ?? "",
                    OpeningHours = "",
                    Description = "",
                    MenuItems = new List<MenuItemDto>(),
                    Comments = new List<CommentDetailDto>(),
                    NearbyRestaurants = new List<RestaurantDTO>()
                })
                .ToListAsync();

            return Ok(result);
        }
    }
}
