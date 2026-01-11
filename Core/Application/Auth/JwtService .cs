using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SDOPL.Core.Domain.Abstractions;
using SDOPL.Infrastructure.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SDOPL.Core.Application.Auth
{
    public class JwtService : IJwtService
    {
        private readonly UserManager<Account> _userManager;
        private readonly AuthSettings _settings;

        public JwtService(
            UserManager<Account> userManager,
            IOptions<AuthSettings> options)
        {
            _userManager = userManager;
            _settings = options.Value;
        }

        public async Task<string> GenerateTokenAsync(Account user)
        {
            var roles = await _userManager.GetRolesAsync(user);

            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Name, user.UserName!),
            new Claim(ClaimTypes.Email, user.Email!)
        };

            claims.AddRange(roles.Select(r =>
                new Claim(ClaimTypes.Role, r)));

            var token = new JwtSecurityToken(
                expires: DateTime.UtcNow.Add(_settings.Expires),
                claims: claims,
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(_settings.SecretKey)),
                    SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
