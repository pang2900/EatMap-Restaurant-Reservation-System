using EatMapBackend.Models;
using System.Security.Claims;

namespace EatMapBackend.Services.Interfaces
{
    public interface ITokenService
    {
        Task<string> GenerateJwtToken(Member member, bool isTemp = false, string? email = null);
        ClaimsPrincipal ValidateToken(string token);
    }
}