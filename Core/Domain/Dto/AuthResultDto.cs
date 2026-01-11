namespace SDOPL.Core.Domain.Dto
{
    public class AuthResultDto
    {
        public string Token { get; set; } = default!;
        public string Role { get; set; } = default!;
    }
}
