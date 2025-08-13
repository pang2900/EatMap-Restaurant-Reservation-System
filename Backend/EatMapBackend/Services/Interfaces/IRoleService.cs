using System.Collections.Generic;
using System.Threading.Tasks;
using EatMapBackend.Dtos.Role;
using EatMapBackend.Dtos;

namespace EatMapBackend.Services.Interfaces
{
    public interface IRoleService
    {
        Task<IEnumerable<RoleDto>> GetRolesAsync(PagingParameters queryParams);
        Task<RoleDto?> GetRoleByIdAsync(int id);
        Task<RoleDto> CreateRoleAsync(RoleDto roleDto);
        Task<RoleDto?> UpdateRoleAsync(int id, RoleDto roleDto);
        Task<bool> DeleteRoleAsync(int id);
    }
} 