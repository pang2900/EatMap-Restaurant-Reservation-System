
using Google.Apis.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using EatMapBackend.Dtos.Auth;
using EatMapBackend.Models;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows; // Add this namespace for GoogleAuthorizationCodeFlow
 // Add this namespace for GoogleAuthorizationCodeFlow

using System;

namespace EatMapBackend.Controllers.Member
{
    [Route("api/auth")]
    [ApiController]
    public class GoogleAuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly EatMapV2Context _context;

        public GoogleAuthController(IConfiguration configuration, EatMapV2Context context)
        {
            _configuration = configuration;
            _context = context;
        }

        [HttpPost("google")]
        public async Task<IActionResult> GoogleSignIn([FromBody] GoogleAuthRequestDto request)
        {
            if (string.IsNullOrEmpty(request.Code))
            {
                return BadRequest(new { success = false, message = "Authorization code is missing." });
            }

            try
            {
                var payload = await ValidateGoogleToken(request.Code);
                if (payload == null)
                {
                    return BadRequest(new { success = false, message = "Invalid Google token." });
                }

                var googleId = payload.Subject;
                var email = payload.Email;
                var name = payload.Name;

                // 1. Find user by GoogleId in MemberLogins table
                var memberLogin = await _context.MemberLogins
                    .Include(ml => ml.Member)
                    .FirstOrDefaultAsync(ml => ml.LoginProvider == "Google" && ml.ProviderKey == googleId);

                if (memberLogin != null)
                {
                    // User exists
                    var member = memberLogin.Member;
                    if (member.IsTemp)
                    {
                        // User is temporary, needs phone verification
                        var tempToken = GenerateJwtToken(member, true, email);
                        return Ok(new 
                        { 
                            success = true, 
                            message = "Google account linked, please verify phone number to complete registration.",
                            data = new { token = tempToken } 
                        });
                    }
                    else
                    {
                        // User is a full member, log them in
                        var token = GenerateJwtToken(member, false);
                        return Ok(new 
                        { 
                            success = true, 
                            message = "Login successful.",
                            data = new { token = token } 
                        });
                    }
                }
                else
                {
                    // 2. New user, create a temporary account
                    var newMember = new EatMapBackend.Models.Member
                    {
                        Nickname = name, // Use Google name as initial nickname
                        RegisterDate = DateTime.UtcNow,
                        IsTemp = true,
                        StatusId = 1 // Assuming 1 is 'Active'
                    };

                    var newLogin = new MemberLogin
                    {
                        Member = newMember,
                        LoginProvider = "Google",
                        ProviderKey = googleId,
                        Verified = true, // Google account is verified
                        BindDate = DateTime.UtcNow
                    };

                    _context.Members.Add(newMember);
                    _context.MemberLogins.Add(newLogin);
                    await _context.SaveChangesAsync();

                    var tempToken = GenerateJwtToken(newMember, true, email);
                    return Ok(new 
                    { 
                        success = true, 
                        message = "Google account recognized, please provide a phone number to complete registration.",
                        data = new { token = tempToken } 
                    });
                }
            }
            catch (Exception ex)
            {
                // Log the exception (using your logging framework)
                return StatusCode(500, new { success = false, message = "An unexpected error occurred.", error = ex.Message });
            }
        }

        private async Task<GoogleJsonWebSignature.Payload> ValidateGoogleToken(string code)
        {
            var clientId = _configuration["GoogleAuthSettings:ClientId"];
            var clientSecret = _configuration["GoogleAuthSettings:ClientSecret"];
            var redirectUri = "postmessage";

            var clientSecrets = new ClientSecrets
            {
                ClientId = clientId,
                ClientSecret = clientSecret
            };

            var flow = new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
            {
                ClientSecrets = clientSecrets,
                Scopes = new[] { "email", "profile" }
            });

            var tokenResponse = await flow.ExchangeCodeForTokenAsync("me", code, redirectUri, System.Threading.CancellationToken.None);

            return await GoogleJsonWebSignature.ValidateAsync(tokenResponse.IdToken);
        }

        private string GenerateJwtToken(EatMapBackend.Models.Member member, bool isTemporary, string? email = null)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"];
            if (string.IsNullOrEmpty(secretKey))
            {
                throw new InvalidOperationException("JwtSettings:SecretKey not found in configuration.");
            }
            var issuer = jwtSettings["Issuer"];
            var audience = jwtSettings["Audience"];

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, member.MemberId.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.NameIdentifier, member.MemberId.ToString()),
                new Claim(ClaimTypes.Name, member.Nickname!),
                new Claim(ClaimTypes.MobilePhone, member.Phone ?? string.Empty),
                new Claim("isTemporary", isTemporary.ToString(), ClaimValueTypes.Boolean)
            };

            if (isTemporary) // Always add email claim for temporary tokens
            {
                claims.Add(new Claim(ClaimTypes.Email, email ?? string.Empty)); // Add email or empty string if null
            }

            if (!isTemporary)
            {
                // Add roles or other claims for full members
                claims.Add(new Claim(ClaimTypes.Role, "Member"));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.Now.AddHours(isTemporary ? 2 : 24); // Token expiry (臨時 token 延長至 2 小時)

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
