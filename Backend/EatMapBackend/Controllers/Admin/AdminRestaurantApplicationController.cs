using EatMapBackend.Dtos;
using EatMapBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EatMapBackend.Controllers.Admin
{
    [Route("api/admin/restaurant-applications")]
    [ApiController]
    [Authorize(Roles = "admin,SystemAdmin")]
    public class AdminRestaurantApplicationController : ControllerBase
    {
        private readonly EatMapV2Context _context;
        private readonly ILogger<AdminRestaurantApplicationController> _logger;

        public AdminRestaurantApplicationController(EatMapV2Context context, ILogger<AdminRestaurantApplicationController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetApplications([FromQuery] string? status)
        {
            IQueryable<RestaurantManagerApplication> query = _context.RestaurantManagerApplications
                .Include(rma => rma.Member);

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(a => a.Status == status);
            }

            var applications = await query.OrderByDescending(a => a.SubmittedAt).ToListAsync();

            _logger.LogInformation("Admin retrieved {Count} restaurant manager applications with status '{Status}'.", applications.Count, status ?? "All");
            return Ok(applications);
        }

        [HttpGet("pending-count")]
        public async Task<IActionResult> GetPendingApplicationsCount()
        {
            try
            {
                var count = await _context.RestaurantManagerApplications
                    .CountAsync(a => a.Status == "Pending");

                _logger.LogInformation("Admin retrieved pending restaurant applications count: {Count}", count);
                return Ok(count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving pending restaurant applications count");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}/review")]
        public async Task<ActionResult<Result>> ReviewApplication(int id, [FromBody] ReviewDto reviewDto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var application = await _context.RestaurantManagerApplications
                    .Include(a => a.Member)
                    .FirstOrDefaultAsync(a => a.ApplicationId == id);

                if (application == null)
                {
                    _logger.LogWarning("Restaurant manager application with ID {ApplicationId} not found for review.", id);
                    return NotFound(Result.Fail("申請不存在。", 404));
                }

                if (application.Status != "Pending")
                {
                    _logger.LogWarning("Attempted to review application {ApplicationId} which is not in 'Pending' status. Current status: {Status}", id, application.Status);
                    return BadRequest(Result.Fail("只有待處理的申請才能被審核。", 400));
                }

                var adminIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (adminIdClaim == null || !int.TryParse(adminIdClaim.Value, out int adminId))
                {
                    _logger.LogError("Admin ID claim not found or invalid during application review.");
                    return Unauthorized(Result.Fail("無法識別管理員身份。", 401));
                }

                application.ReviewedBy = adminId;
                application.ReviewedAt = DateTime.Now;

                string notificationContent;
                string logDescription;

                if (reviewDto.Status == "Approved")
                {
                    application.Status = "Approved";
                    notificationContent = $"您的餐廳經理申請已獲批准！餐廳名稱：{application.RestaurantName}，聯絡電話：{application.Phone}。初始登入密碼為：[請提供初始密碼或引導至設定頁面]";
                    logDescription = $"批准餐廳經理申請: {application.RestaurantName}";

                    var newRestaurant = new Models.Restaurant
                    {
                        Name = application.RestaurantName,
                        Address = application.Address,
                        Phone = application.Phone,
                        NormalizedPhone = application.NormalizedPhone,
                        IsActive = "Inactive",
                        CreatedDate = DateTime.Now,
                        UpdatedDate = DateTime.Now,
                        PriceRange = "$",
                        ServiceMode = "Dine-in",
                        LastModifiedBy = User.Identity?.Name ?? "System",
                        Latitude = 0,
                        Longitude = 0
                    };
                    await _context.Restaurants.AddAsync(newRestaurant);
                    await _context.SaveChangesAsync();

                    var restaurantOwnerRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleCode == "restaurantowner");
                    if (restaurantOwnerRole == null)
                    {
                        _logger.LogError("RestaurantOwner role not found. Cannot assign role to member {MemberId}.", application.Member!.MemberId);
                        await transaction.RollbackAsync();
                        return StatusCode(500, Result.Fail("伺服器配置錯誤：找不到餐廳擁有者角色。", 500));
                    }

                    var existingMemberRole = await _context.MemberRoles
                        .FirstOrDefaultAsync(mr => mr.MemberId == application.MemberId && mr.RoleId == restaurantOwnerRole.RoleId);

                    if (existingMemberRole == null)
                    {
                        await _context.MemberRoles.AddAsync(new MemberRole
                        {
                            MemberId = application.MemberId,
                            RoleId = restaurantOwnerRole.RoleId,
                            EffectiveDate = DateTime.Now,
                            Status = "Active",
                            CreatedDate = DateTime.Now,
                            UpdatedDate = DateTime.Now
                        });
                    }
                    else
                    {
                        existingMemberRole.Status = "Active";
                        existingMemberRole.UpdatedDate = DateTime.Now;
                        _context.MemberRoles.Update(existingMemberRole);
                    }
                    await _context.SaveChangesAsync();

                    var ownerStaffRole = await _context.RestaurantStaffRoles.FirstOrDefaultAsync(rsr => rsr.RoleName == "Owner");
                    if (ownerStaffRole == null)
                    {
                        _logger.LogError("Owner staff role not found. Cannot assign staff role to member {MemberId} for restaurant {RestaurantId}.", application.Member!.MemberId, newRestaurant.RestaurantId);
                        await transaction.RollbackAsync();
                        return StatusCode(500, Result.Fail("伺服器配置錯誤：找不到員工擁有者角色。", 500));
                    }

                    await _context.RestaurantStaff.AddAsync(new RestaurantStaff
                    {
                        MemberId = application.MemberId,
                        RestaurantId = newRestaurant.RestaurantId,
                        StaffRoleId = ownerStaffRole.StaffRoleId,
                        IsActive = true,
                        JoinedDate = DateTime.Now
                    });
                    await _context.SaveChangesAsync();
                }
                else
                {
                    application.Status = "Rejected";
                    notificationContent = $"您的餐廳經理申請已被拒絕。餐廳名稱：{application.RestaurantName}，聯絡電話：{application.Phone}。原因：{reviewDto.RejectReason ?? "無"}";
                    logDescription = $"拒絕餐廳經理申請: {application.RestaurantName}. 原因: {reviewDto.RejectReason}";
                }

                _context.RestaurantManagerApplications.Update(application);
                await _context.SaveChangesAsync();

                await _context.Notifications.AddAsync(new Notification
                {
                    ReceiverMemberId = application.MemberId,
                    SenderType = "System",
                    NotificationType = "RestaurantApplyResult",
                    Title = "餐廳經理申請結果",
                    Content = notificationContent,
                    CreatedDate = DateTime.Now,
                    IsPush = true,
                    Priority = 1,
                    TargetType = "RestaurantManagerApplication",
                    TargetId = application.ApplicationId
                });
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                _logger.LogInformation("Admin {AdminId} reviewed application {ApplicationId} as {Status}. Transaction committed.", adminId, id, application.Status);
                return Ok(Result.Success("審核成功。", 200));
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error reviewing restaurant application {ApplicationId}.", id);
                return StatusCode(500, Result.Fail($"伺服器內部錯誤：{ex.Message}", 500));
            }
        }
    }
}
