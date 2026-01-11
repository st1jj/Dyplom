using Microsoft.AspNetCore.Identity;

namespace SDOPL.Infrastructure.Identity
{
    public class Account: IdentityUser
    {
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;

      
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAt { get; set; }

      
        public Guid? DoctorId { get; set; }
        public Guid? PatientId { get; set; }
    }
}
