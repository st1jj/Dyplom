using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;

namespace SDOPL.Core.Application.Doctors.Commands
{
    public class AddQuickNoteCommandHandler
    {
        private readonly IDoctorRepository _repo;
        public AddQuickNoteCommandHandler(IDoctorRepository repo) => _repo = repo;
        public async Task Handle(AddQuickNoteCommand cmd, CancellationToken ct = default)
        {
            var doctor = await _repo.GetByUserIdAsync(cmd.UserId, ct);
            if (doctor == null) return;
            var note = new QuickNote { Id = Guid.NewGuid(), DoctorId = doctor.Id, Content = cmd.Content, CreatedAt = DateTime.UtcNow };
            await _repo.AddQuickNoteAsync(note, ct);
        }
    }
}
