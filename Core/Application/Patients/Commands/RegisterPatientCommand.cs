namespace SDOPL.Core.Application.Patients.Commands
{
    public record RegisterPatientCommand(string Name, string Email, string Phone, string Password);
}
