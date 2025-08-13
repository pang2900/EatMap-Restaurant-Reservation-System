using Microsoft.AspNetCore.Mvc;
using EatMapBackend.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using EatMapBackend.Dtos.Role;

namespace EatMapBackend.Controllers.SystemArea
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // 所有角色相關的API都需要授權
    public class RoleController : ControllerBase
    {
        private readonly EatMapV2Context _context;

        public RoleController(EatMapV2Context context)
        {
            _context = context;
        }

        /// <summary>
        /// 獲取所有角色
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllRoles()
        {
            var roles = await _context.Roles.ToListAsync();
            return Ok(new { success = true, data = roles });
        }

        /// <summary>
        /// 獲取指定角色
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRoleById(int id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null)
            {
                return NotFound(new { success = false, message = "角色不存在" });
            }
            return Ok(new { success = true, data = role });
        }

        /// <summary>
        /// 獲取會員的所有角色
        /// </summary>
        [HttpGet("member/{memberId}/roles")]
        public async Task<IActionResult> GetMemberRoles(int memberId)
        {
            var roles = await _context.MemberRoles
                .Where(mr => mr.MemberId == memberId)
                .Include(mr => mr.Role) // 假設 MemberRole 模型中有導航屬性到 Role
                .Select(mr => mr.Role)
                .ToListAsync();

            if (roles == null || !roles.Any())
            {
                return NotFound(new { success = false, message = "會員沒有任何角色" });
            }

            return Ok(new { success = true, data = roles });
        }
    }
}
