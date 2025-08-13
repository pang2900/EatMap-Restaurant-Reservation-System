using Microsoft.AspNetCore.Mvc;
using EatMapBackend.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using EatMapBackend.Dtos.Role;
using EatMapBackend.Dtos.Admin;

namespace EatMapBackend.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/roles")]
    [Authorize(Roles = "admin,SystemAdmin")]
    public class AdminRoleController : ControllerBase
    {
        private readonly EatMapV2Context _context;

        public AdminRoleController(EatMapV2Context context)
        {
            _context = context;
        }

        /// <summary>
        /// 獲取所有角色
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllRoles([FromQuery] string? status = null, [FromQuery] bool includeInactive = false)
        {
            var query = _context.Roles.AsQueryable();

            if (!includeInactive)
            {
                query = query.Where(r => r.Status == "Active");
            }

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(r => r.Status == status);
            }

            var roles = await query
                .OrderBy(r => r.Level)
                .ThenBy(r => r.RoleName)
                .ToListAsync();

            return Ok(new { success = true, data = roles });
        }

        /// <summary>
        /// 創建角色
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateRole([FromBody] RoleDto dto)
        {
            // Check if a role with this level already exists
            var existingRole = await _context.Roles.FirstOrDefaultAsync(r => r.Level == dto.Level);
            if (existingRole != null)
            {
                return BadRequest(new { success = false, message = $"等級 {dto.Level} 的角色已存在" });
            }

            var role = new Role
            {
                RoleId = dto.Level, // Set RoleId equal to Level
                RoleName = dto.RoleName,
                RoleCode = dto.RoleCode ?? "", // Add RoleCode field
                Level = dto.Level,
                Permissions = dto.Permissions ?? "", // Ensure not null
                Description = dto.Description ?? "", // Ensure not null
                Status = dto.Status ?? "Active",
                CreatedDate = System.DateTime.UtcNow
            };
            _context.Roles.Add(role);
            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "角色創建成功", data = role });
        }

        /// <summary>
        /// 更新角色
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRole(int id, [FromBody] RoleDto dto)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null)
            {
                return NotFound(new { success = false, message = "角色不存在" });
            }

            role.RoleName = dto.RoleName;
            role.RoleCode = dto.RoleCode ?? role.RoleCode;
            role.Level = dto.Level;
            role.Permissions = dto.Permissions ?? role.Permissions;
            role.Description = dto.Description ?? role.Description;
            role.Status = dto.Status ?? role.Status;
            role.UpdatedDate = System.DateTime.UtcNow;

            _context.Entry(role).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "角色更新成功", data = role });
        }

        /// <summary>
        /// 刪除角色
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRole(int id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null)
            {
                return NotFound(new { success = false, message = "角色不存在" });
            }

            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "角色刪除成功" });
        }

        /// <summary>
        /// 分配角色給會員
        /// </summary>
        [HttpPost("assign")]
        public async Task<IActionResult> AssignRoleToMember([FromBody] AssignRoleDto dto)
        {
            var member = await _context.Members.FindAsync(dto.MemberId);
            if (member == null)
            {
                return NotFound(new { success = false, message = "會員不存在" });
            }

            var role = await _context.Roles.FindAsync(dto.RoleId);
            if (role == null)
            {
                return NotFound(new { success = false, message = "角色不存在" });
            }

            var memberRole = new MemberRole
            {
                MemberId = dto.MemberId,
                RoleId = dto.RoleId,
                EffectiveDate = dto.EffectiveDate ?? System.DateTime.UtcNow,
                ExpireDate = dto.ExpireDate,
                Status = dto.Status ?? "Active",
                Note = dto.Note,
                CreatedDate = System.DateTime.UtcNow
            };
            _context.MemberRoles.Add(memberRole);
            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "角色分配成功" });
        }

        /// <summary>
        /// 移除會員角色
        /// </summary>
        [HttpDelete("unassign")]
        public async Task<IActionResult> UnassignRoleFromMember([FromQuery] int memberId, [FromQuery] int roleId)
        {
            var memberRole = await _context.MemberRoles
                .FirstOrDefaultAsync(mr => mr.MemberId == memberId && mr.RoleId == roleId);

            if (memberRole == null)
            {
                return NotFound(new { success = false, message = "會員未擁有該角色" });
            }

            _context.MemberRoles.Remove(memberRole);
            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "角色移除成功" });
        }

        /// <summary>
        /// 獲取角色詳情
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRoleById(int id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null)
            {
                return NotFound(new { success = false, message = "角色不存在" });
            }

            // 獲取擁有此角色的會員數量
            var memberCount = await _context.MemberRoles
                .CountAsync(mr => mr.RoleId == id && mr.Status == "Active");

            var roleDetail = new
            {
                role.RoleId,
                role.RoleName,
                role.RoleCode,
                role.Level,
                role.Permissions,
                role.Description,
                role.Status,
                role.CreatedDate,
                role.UpdatedDate,
                MemberCount = memberCount
            };

            return Ok(new { success = true, data = roleDetail });
        }

        /// <summary>
        /// 獲取角色權限
        /// </summary>
        [HttpGet("{id}/permissions")]
        public async Task<IActionResult> GetRolePermissions(int id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null)
            {
                return NotFound(new { success = false, message = "角色不存在" });
            }

            // 解析權限字符串為數組
            var permissions = string.IsNullOrEmpty(role.Permissions) 
                ? new string[0] 
                : role.Permissions.Split(',', StringSplitOptions.RemoveEmptyEntries);

            return Ok(new { 
                success = true, 
                data = new { 
                    roleId = role.RoleId,
                    roleName = role.RoleName,
                    permissions = permissions 
                } 
            });
        }

        /// <summary>
        /// 更新角色權限
        /// </summary>
        [HttpPut("{id}/permissions")]
        public async Task<IActionResult> UpdateRolePermissions(int id, [FromBody] UpdateRolePermissionsDto dto)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null)
            {
                return NotFound(new { success = false, message = "角色不存在" });
            }

            // 將權限數組轉換為逗號分隔的字符串
            role.Permissions = dto.Permissions != null && dto.Permissions.Length > 0 
                ? string.Join(",", dto.Permissions) 
                : "";
            role.UpdatedDate = DateTime.UtcNow;

            _context.Entry(role).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new { success = true, message = "角色權限更新成功", data = role });
        }

        /// <summary>
        /// 切換角色狀態
        /// </summary>
        [HttpPut("{id}/toggle-status")]
        public async Task<IActionResult> ToggleRoleStatus(int id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null)
            {
                return NotFound(new { success = false, message = "角色不存在" });
            }

            role.Status = role.Status == "Active" ? "Inactive" : "Active";
            role.UpdatedDate = DateTime.UtcNow;

            _context.Entry(role).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new { 
                success = true, 
                message = $"角色已{(role.Status == "Active" ? "啟用" : "停用")}", 
                data = new { role.RoleId, role.Status } 
            });
        }

        /// <summary>
        /// 獲取角色層級結構
        /// </summary>
        [HttpGet("hierarchy")]
        public async Task<IActionResult> GetRoleHierarchy()
        {
            var roles = await _context.Roles
                .OrderBy(r => r.Level)
                .Select(r => new
                {
                    r.RoleId,
                    r.RoleName,
                    r.RoleCode,
                    r.Level,
                    r.Description,
                    r.Status, // 添加 Status 字段
                    MemberCount = _context.MemberRoles.Count(mr => mr.RoleId == r.RoleId && mr.Status == "Active")
                })
                .ToListAsync();

            var hierarchy = roles.GroupBy(r => r.Level)
                .OrderBy(g => g.Key)
                .Select(g => new
                {
                    Level = g.Key,
                    Roles = g.Select(role => new
                    {
                        role.RoleId,
                        role.RoleName,
                        role.RoleCode,
                        role.Level,
                        role.Description,
                        Status = role.Status, // 確保 Status 被包含在返回的角色對象中
                        MemberCount = role.MemberCount
                    }).ToList()
                })
                .ToList();

            return Ok(new { success = true, data = hierarchy });
        }

        /// <summary>
        /// 獲取角色使用統計
        /// </summary>
        [HttpGet("statistics")]
        public async Task<IActionResult> GetRoleStatistics()
        {
            var totalRoles = await _context.Roles.CountAsync();
            var activeRoles = await _context.Roles.CountAsync(r => r.Status == "Active");
            var inactiveRoles = totalRoles - activeRoles;

            // 按角色統計會員數量 - 使用 Join 避免嵌套聚合
            var roleUsage = await (from role in _context.Roles
                                   let memberCount = _context.MemberRoles.Where(mr => mr.RoleId == role.RoleId && mr.Status == "Active").Count()
                                   let totalAssigned = _context.MemberRoles.Where(mr => mr.RoleId == role.RoleId).Count()
                                   select new
                                   {
                                       role.RoleId,
                                       role.RoleName,
                                       role.Level,
                                       role.Status,
                                       MemberCount = memberCount,
                                       TotalAssigned = totalAssigned
                                   })
                                   .OrderByDescending(r => r.MemberCount)
                                   .ToListAsync();

            // 按等級統計 - 分步驟計算避免嵌套聚合
            var levelStatsQuery = await _context.Roles
                .GroupBy(r => r.Level)
                .Select(g => new
                {
                    Level = g.Key,
                    RoleCount = g.Count(),
                    ActiveRoleCount = g.Count(r => r.Status == "Active"),
                    RoleIds = g.Select(r => r.RoleId).ToList()
                })
                .ToListAsync();

            var levelStats = new List<object>();
            foreach (var levelGroup in levelStatsQuery)
            {
                var totalMembers = await _context.MemberRoles
                    .Where(mr => levelGroup.RoleIds.Contains(mr.RoleId) && mr.Status == "Active")
                    .CountAsync();

                levelStats.Add(new
                {
                    Level = levelGroup.Level,
                    RoleCount = levelGroup.RoleCount,
                    ActiveRoleCount = levelGroup.ActiveRoleCount,
                    TotalMembers = totalMembers
                });
            }

            var statistics = new
            {
                Summary = new
                {
                    TotalRoles = totalRoles,
                    ActiveRoles = activeRoles,
                    InactiveRoles = inactiveRoles,
                    TotalAssignments = await _context.MemberRoles.CountAsync(mr => mr.Status == "Active")
                },
                RoleUsage = roleUsage,
                LevelStatistics = levelStats
            };

            return Ok(new { success = true, data = statistics });
        }

        /// <summary>
        /// 獲取可用權限列表
        /// </summary>
        [HttpGet("available-permissions")]
        public async Task<IActionResult> GetAvailablePermissions()
        {
            await Task.CompletedTask;

            var permissions = new[]
            {
                new { category = "會員管理", permissions = new[] { "member.view", "member.create", "member.edit", "member.delete", "member.ban" } },
                new { category = "餐廳管理", permissions = new[] { "restaurant.view", "restaurant.create", "restaurant.edit", "restaurant.delete", "restaurant.approve" } },
                new { category = "預約管理", permissions = new[] { "reservation.view", "reservation.create", "reservation.edit", "reservation.cancel", "reservation.confirm" } },
                new { category = "評論管理", permissions = new[] { "comment.view", "comment.edit", "comment.delete", "comment.moderate" } },
                new { category = "通知管理", permissions = new[] { "notification.view", "notification.send", "notification.template" } },
                new { category = "報表分析", permissions = new[] { "report.view", "report.export", "analytics.view" } },
                new { category = "系統管理", permissions = new[] { "system.settings", "system.logs", "system.backup", "role.manage" } }
            };

            return Ok(new { success = true, data = permissions });
        }
    }
}