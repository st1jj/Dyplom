using Microsoft.EntityFrameworkCore;
using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;
using System;

namespace SDOPL.Infrastructure.Persistence
{
    public class PatientRepository : IPatientRepository
    {
        private readonly SDOPLDbContext _context;
        public PatientRepository(SDOPLDbContext context) => _context = context;

        public async Task AddAsync(Patient patient, CancellationToken cancellationToken = default)
        {
            patient.RegisteredAt = DateTime.UtcNow; 
            await _context.Patients.AddAsync(patient, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }


        public async Task<Patient?> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default)
        {
            return await _context.Patients
                .Include(p => p.Visits)
                .Include(p => p.Prescriptions)
                .Include(p => p.Referrals)
                .Include(p => p.Recommendations)
                .Include(p => p.Children)
                .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
        }

        public async Task<IEnumerable<Patient>> GetPatientsRegisteredAsync(
         DateTime from,
         DateTime to,
         CancellationToken cancellationToken = default)
        {
            return await _context.Patients
                .Where(p => p.RegisteredAt >= from && p.RegisteredAt <= to)
                .ToListAsync(cancellationToken);
        }

        public async Task UpdateContactAsync(string userId, string email, string phone, CancellationToken cancellationToken = default)
        {
            var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
            if (patient != null)
            {
                patient.Email = email;
                patient.Phone = phone;
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
