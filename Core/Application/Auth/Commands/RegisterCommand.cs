namespace SDOPL.Core.Application.Auth.Commands
{
    public record RegisterCommand(
       string UserName,
       string Email,
       string Password,
       string Role,
       string FullName,
       string Phone
   );
}
