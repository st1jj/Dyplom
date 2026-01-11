using SDOPL.Infrastructure.Identity;

namespace SDOPL.Core.Domain.Abstractions
{
    public interface IJwtService
    {
        Task<string> GenerateTokenAsync(Account user);
    }
}
