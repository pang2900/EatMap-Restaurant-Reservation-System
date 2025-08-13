
// /*
// using EatMapBackend.Dtos.Reservation;
// using EatMapBackend.Models;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;
// using System.Security.Claims;

// namespace EatMapBackend.Controllers
// {
//     [Route("api/[controller]")]
//     [ApiController]
//     public class ReservationsController : ControllerBase
//     {
//         private readonly EatMapV2Context _context;

//         public ReservationsController(EatMapV2Context context)
//         {
//             _context = context;
//         }

//         [HttpPost]
//         [Authorize]
//         public async Task<ActionResult<Reservation>> CreateReservation(CreateReservationDto reservationDto)
//         {
//             // 1. Get MemberId from token
//             var memberIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
//             if (memberIdClaim == null || !int.TryParse(memberIdClaim.Value, out var memberId))
//             {
//                 return Unauthorized("Invalid user token.");
//             }

//             // 2. Find the available slot
//             var slot = await _context.TimeSlots.FirstOrDefaultAsync(ts => ts.RestaurantId == reservationDto.RestaurantId && ts.StartTime == reservationDto.ReservationTime);

//             // 3. Validation
//             if (slot == null || !slot.IsActive)
//             {
//                 return BadRequest("This reservation slot is no longer available.");
//             }

//             if (reservationDto.PartySize <= 0 || reservationDto.PartySize > (slot.AvailableSeats - slot.BookedSeats))
//             {
//                 return BadRequest($"Number of guests must be between 1 and {slot.AvailableSeats - slot.BookedSeats}.");
//             }

//             // 4. Create Reservation and update slot
//             var reservation = new Reservation
//             {
//                 MemberId = memberId,
//                 RestaurantId = reservationDto.RestaurantId,
//                 ReserveDate = dateTimeValidation.ParsedDate!.Value,
//                 ReserveTime = dateTimeValidation.ParsedTime!.Value,
//                 PartySize = reservationDto.PartySize,
//                 SpecialRequests = reservationDto.SpecialRequests,
//                 Status = ReservationStatus.Pending, // Assuming Pending status
//                 CreatedAt = DateTime.UtcNow,
//                 UpdatedAt = DateTime.UtcNow
//             };

//             // Mark the slot as inactive since it's now booked
//             slot.BookedSeats += reservationDto.PartySize;
//             slot.UpdatedAt = DateTime.UtcNow;

//             _context.ReservationsNew.Add(reservation);
//             _context.Entry(slot).State = EntityState.Modified;

//             await _context.SaveChangesAsync();

//             return CreatedAtAction(nameof(GetReservationById), new { id = reservation.Id }, reservation);
//         }

//         // Helper method to get reservation by id (for CreatedAtAction)
//         [HttpGet("{id}")]
//         [Authorize]
//         public async Task<ActionResult<ReservationNew>> GetReservationById(int id)
//         {
//             var memberIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
//             if (memberIdClaim == null || !int.TryParse(memberIdClaim.Value, out var memberId))
//             {
//                 return Unauthorized("Invalid user token.");
//             }

//             var reservation = await _context.ReservationsNew.FindAsync(id);

//             if (reservation == null)
//             {
//                 return NotFound();
//             }

//             // Ensure the user is requesting their own reservation
//             if (reservation.MemberId != memberId)
//             {
//                 // Optionally, check for admin/staff roles here
//                 return Forbid();
//             }

//             return Ok(reservation);
//         }

//         /// <summary>
//         /// 獲取當前登入會員的所有預約紀錄
//         /// </summary>
//         [HttpGet("my-reservations")]
//         [Authorize]
//         public async Task<ActionResult<IEnumerable<ReservationNew>>> GetMyReservations()
//         {
//             var memberIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
//             if (memberIdClaim == null || !int.TryParse(memberIdClaim.Value, out var memberId))
//             {
//                 return Unauthorized("Invalid user token.");
//             }

//             var reservations = await _context.ReservationsNew
//                 .Where(r => r.MemberId == memberId)
//                 .OrderByDescending(r => r.CreatedAt)
//                 .ToListAsync();

//             return Ok(reservations);
//         }

//         /// <summary>
//         /// 取消會員的預約
//         /// </summary>
//         /// <param name="id">預約ID</param>
//         [HttpPut("{id}/cancel")]
//         [Authorize]
//         public async Task<IActionResult> CancelReservation(int id)
//         {
//             var memberIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
//             if (memberIdClaim == null || !int.TryParse(memberIdClaim.Value, out var memberId))
//             {
//                 return Unauthorized("Invalid user token.");
//             }

//             var reservation = await _context.ReservationsNew.FindAsync(id);

//             if (reservation == null)
//             {
//                 return NotFound("預約不存在。");
//             }

//             if (reservation.MemberId != memberId)
//             {
//                 return Forbid("您無權取消此預約。");
//             }

//             // 檢查預約狀態，確保只能取消未完成的預約
//             if (reservation.Status == ReservationStatus.Cancelled) // 假設 2 代表已取消
//             {
//                 return BadRequest("此預約已取消。");
//             }

//             reservation.Status = ReservationStatus.Cancelled; // 設定為已取消
//             reservation.CancelledAt = DateTime.UtcNow;
//             reservation.UpdatedAt = DateTime.UtcNow;

//             _context.Entry(reservation).State = EntityState.Modified;

//             try
//             {
//                 await _context.SaveChangesAsync();
//             }
//             catch (DbUpdateConcurrencyException)
//             {
//                 if (!ReservationExists(id))
//                 {
//                     return NotFound();
//                 }
//                 else
//                 {
//                     throw;
//                 }
//             }

//             return Ok(new { success = true, message = "預約已成功取消。" });
//         }

//         /// <summary>
//         /// 修改會員的預約
//         /// </summary>
//         /// <param name="id">預約ID</param>
//         /// <param name="dto">包含修改資訊的DTO</param>
//         [HttpPut("{id}/update")]
//         [Authorize]
//         public async Task<IActionResult> UpdateReservation(int id, [FromBody] UpdateReservationDto dto)
//         {
//             var memberIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
//             if (memberIdClaim == null || !int.TryParse(memberIdClaim.Value, out var memberId))
//             {
//                 return Unauthorized("Invalid user token.");
//             }

//             var reservation = await _context.ReservationsNew.FindAsync(id);

//             if (reservation == null)
//             {
//                 return NotFound("預約不存在。");
//             }

//             if (reservation.MemberId != memberId)
//             {
//                 return Forbid("您無權修改此預約。");
//             }

//             // 檢查預約狀態，確保只能修改未完成的預約
//             if (reservation.Status == ReservationStatus.Cancelled) // 假設 2 代表已取消
//             {
//                 return BadRequest("已取消的預約無法修改。");
//             }

//             if (dto.ReservationTime.HasValue) reservation.ReservationTime = dto.ReservationTime.Value;
//             if (dto.PartySize.HasValue) reservation.PartySize = dto.PartySize.Value;
//             if (!string.IsNullOrEmpty(dto.SpecialRequests)) reservation.SpecialRequests = dto.SpecialRequests;

//             reservation.UpdatedAt = DateTime.UtcNow;

//             _context.Entry(reservation).State = EntityState.Modified;

//             try
//             {
//                 await _context.SaveChangesAsync();
//             }
//             catch (DbUpdateConcurrencyException)
//             {
//                 if (!ReservationExists(id))
//                 {
//                     return NotFound();
//                 }
//                 else
//                 {
//                     throw;
//                 }
//             }

//             return Ok(new { success = true, message = "預約已成功修改。" });
//         }

//         private bool ReservationExists(int id)
//         {
//             return _context.ReservationsNew.Any(e => e.Id == id);
//         }
//     }
// }
// */
