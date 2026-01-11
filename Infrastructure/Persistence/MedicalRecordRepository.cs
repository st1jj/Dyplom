using Microsoft.EntityFrameworkCore;
using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Infrastructure.Persistence
{
    public class MedicalRecordRepository : IMedicalRecordRepository
    {
        private readonly SDOPLDbContext _context;
        public MedicalRecordRepository(SDOPLDbContext context) => _context = context;

        public async Task<MedicalRecord?> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default)
        {
            return await _context.MedicalRecords
                .Include(r => r.Scans)
                .Include(r => r.DiseaseHistories)
                .Include(r => r.Allergies)
                .Include(r => r.Medications)
                .Include(r => r.Documents)
                .FirstOrDefaultAsync(r => r.PatientId == patientId, cancellationToken);
        }

        public async Task AddAsync(MedicalRecord record, CancellationToken cancellationToken = default)
        {
            _context.MedicalRecords.Add(record);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task AddScanAsync(MedicalScan scan, CancellationToken cancellationToken = default)
        {
            _context.MedicalScans.Add(scan);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task AddDocumentAsync(ElectronicDocument doc, CancellationToken cancellationToken = default)
        {
            _context.ElectronicDocuments.Add(doc);
            await _context.SaveChangesAsync(cancellationToken);
        }
        public async Task<IEnumerable<DiseaseHistory>> GetDiseaseHistoryAsync(
     DateTime from,
     DateTime to,
     CancellationToken cancellationToken = default)
        {
            return await _context.MedicalRecords
                .SelectMany(r => r.DiseaseHistories)
                .Where(d => d.DiagnosedOn >= from && d.DiagnosedOn <= to)
                .Include(d => d.MedicalRecord)
                .ToListAsync(cancellationToken);
        }

    }
}