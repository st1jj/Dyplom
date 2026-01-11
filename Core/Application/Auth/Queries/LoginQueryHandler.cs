using Microsoft.AspNetCore.Identity;
using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Dto;
using SDOPL.Infrastructure.Identity;

namespace SDOPL.Core.Application.Auth.Queries
{
    public class LoginQueryHandler
    {
        private readonly UserManager<Account> _userManager;
        private readonly IJwtService _jwtService;

        public LoginQueryHandler(
            UserManager<Account> userManager,
            IJwtService jwtService)
        {
            _userManager = userManager;
            _jwtService = jwtService;
        }

        public async Task<AuthResultDto> Handle(LoginQuery query)
        {

            try
            {
                var user = await _userManager.FindByNameAsync(query.UserName)
                ?? throw new Exception("User not found");

                if (!await _userManager.CheckPasswordAsync(user, query.Password))
                    throw new Exception("Invalid password");

                var roles = await _userManager.GetRolesAsync(user);

                return new AuthResultDto
                {
                    Token = await _jwtService.GenerateTokenAsync(user),
                    Role = roles.First()
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Login failed: " + ex.Message);
            }
        }
    }
}