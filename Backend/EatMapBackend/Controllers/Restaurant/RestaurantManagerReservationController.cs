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

namespace EatMapBackend.Controllers.Restaurant
{
    [Route("api/restaurantmanager/restaurants")]
    [ApiController]
    [Authorize(Roles = "restaurantowner, restaurantstaff")]
    public class RestaurantManagerReservationController : ControllerBase
    {
        private readonly EatMapV2Context _context;

        public RestaurantManagerReservationController(EatMapV2Context context)
        {
            _context = context;
        }

        private int? GetMemberIdFromToken()
        {
            var id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(id, out var mid) ? mid : (int?)null;
        }

        [HttpGet("{restaurantId}/AvailableSlots")]
        public async Task<ActionResult<IEnumerable<TimeSlotInfo>>> GetMyRestaurantAvailableSlots(int restaurantId, [FromQuery] DateTime date)
        {
            var memberId = GetMemberIdFromToken();
            if (!memberId.HasValue) return Unauthorized("Invalid Member ID.");

            // 驗證用戶是否為該餐廳的管理者或員工
            var isAuthorized = await _context.RestaurantStaff
                .AnyAsync(rs => rs.MemberId == memberId && rs.RestaurantId == restaurantId);

            if (!isAuthorized)
            {
                return Forbid("You are not authorized to access this restaurant's data.");
            }

            if (restaurantId <= 0)
            {
                return BadRequest("Invalid restaurant ID.");
            }

            var availableSlots = await _context.GetAvailableTimeSlotsAsync(restaurantId, date);

            if (!availableSlots.Any())
            {
                return NotFound("No available slots found for this restaurant on the specified date.");
            }

            return Ok(availableSlots);
        }
    }
}