using Microsoft.AspNetCore.Identity;
using SDOPL.Core.Application.Common;
using SDOPL.Core.Domain.Abstractions;
using SDOPL.Core.Domain.Entities;
using SDOPL.Infrastructure.Identity;
using System.Data;

namespace SDOPL.Core.Application.Auth.Commands
{
    public class RegisterCommandHandler
    {
        private readonly UserManager<Account> _userManager;
        private readonly IPatientRepository _patientRepo;
        private readonly IDoctorRepository _doctorRepo;

        public RegisterCommandHandler(
            UserManager<Account> userManager,
            IPatientRepository patientRepo,
            IDoctorRepository doctorRepo)
        {
            _userManager = userManager;
            _patientRepo = patientRepo;
            _doctorRepo = doctorRepo;
        }

        public async Task Handle(RegisterCommand cmd)
        {
            if (!string.Equals(cmd.Role, Roles.Patient, StringComparison.OrdinalIgnoreCase) &&
    !string.Equals(cmd.Role, Roles.Doctor, StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception("Invalid role");
            }


            var user = new Account
            {
                UserName = cmd.UserName,
                Email = cmd.Email
            };

            var result = await _userManager.CreateAsync(user, cmd.Password);
            if (!result.Succeeded)
                throw new Exception(string.Join(", ",
                    result.Errors.Select(e => e.Description)));

            await _userManager.AddToRoleAsync(user, cmd.Role);

            if (cmd.Role == Roles.Patient)
            {
                await _patientRepo.AddAsync(new Patient
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    Name = cmd.FullName,
                    Email = cmd.Email,
                    Phone = cmd.Phone,
                    RegisteredAt = DateTime.UtcNow
                });
            }
            else
            {
                await _doctorRepo.AddAsync(new Doctor
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    Name = cmd.FullName,
                    Email = cmd.Email
                });
            }
        }
    }
}
