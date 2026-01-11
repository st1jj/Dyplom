using Microsoft.AspNetCore.Mvc;
using SDOPL.Core.Application.Auth.Commands;
using SDOPL.Core.Application.Auth.Queries;
using SDOPL.Core.Domain.Dto;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly RegisterCommandHandler _register;
    private readonly LoginQueryHandler _login;

    public AuthController(
        RegisterCommandHandler register,
        LoginQueryHandler login)
    {
        _register = register;
        _login = login;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterCommand command)
    {
        await _register.Handle(command);
        return Ok();
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResultDto>> Login(LoginQuery query)
    {
        try
        {
            var result = await _login.Handle(query);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            throw;
        }

        return Ok();
    }
}
