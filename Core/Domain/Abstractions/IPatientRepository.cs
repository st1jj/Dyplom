using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Domain.Abstractions
{
    public interface IPatientRepository
    {
        Task AddAsync(Patient patient, CancellationToken cancellationToken = default);
        Task<Patient?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Patient>> GetPatientsRegisteredAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);

        Task UpdateContactAsync(string userId, string email, string phone, CancellationToken cancellationToken = default);
    }
}
