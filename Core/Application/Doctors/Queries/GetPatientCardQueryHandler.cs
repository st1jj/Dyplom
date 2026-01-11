using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.Doctors.Queries
{
    public class GetPatientCardQueryHandler
    {
        private readonly IPatientRepository _repo;
        public GetPatientCardQueryHandler(IPatientRepository repo) => _repo = repo;
        public async Task<Patient?> Handle(GetPatientCardQuery query, CancellationToken ct = default)
            => await _repo.GetByUserIdAsync(query.PatientId.ToString(), ct); 
    }
}
