using SDOPL.Core.Application.Visits.Commands;
using SDOPL.Core.Application.Visits.Queries;
using SDOPL.Core.Domain.Abstractions;
using SDOPL.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore; 
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

using System;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Identity;
using SDOPL.Core.Application.Patients.Commands;
using SDOPL.Core.Application.Patients.Queries;
using SDOPL.Core.Application.MedicalRecords.Commands;
using SDOPL.Core.Application.MedicalRecords.Queries;
using SDOPL.Core.Application.Doctors.Commands;
using SDOPL.Core.Application.Doctors.Queries;
using SDOPL.Core.Application.Reception.Commands;
using SDOPL.Core.Application.Reception.Queries;
using SDOPL.Core.Application.Payments.Commands;
using SDOPL.Core.Application.Payments.Queries;
using SDOPL.Core.Application.Managment.Commands;
using SDOPL.Core.Application.Managment.Queries;
using SDOPL.Core.Application.Auth.Commands;
using SDOPL.Core.Application.Auth.Queries;
using SDOPL.Infrastructure.Identity;
using SDOPL.Core.Application.Auth;
using Microsoft.Extensions.Options;
using System.Text.Json;
using SDOPL.Core.Application.Statistics.Queries;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<SDOPLDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<Account, IdentityRole>()
    .AddEntityFrameworkStores<SDOPLDbContext>()
    .AddDefaultTokenProviders();


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(o =>
{

    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey =
            new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["AuthSettings:SecretKey"]))
    };
    o.Events = new JwtBearerEvents
    {
        OnChallenge = context =>
        {
            context.HandleResponse(); 
            context.Response.StatusCode = 401;
            context.Response.ContentType = "application/json";
            var result = JsonSerializer.Serialize(new { message = "Unauthorized" });
            return context.Response.WriteAsync(result);
        }
    };
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy => policy
            .WithOrigins("http://localhost:5173", "https://localhost:5173") 
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials());
});
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = 401;
        context.Response.ContentType = "application/json";
        var result = JsonSerializer.Serialize(new { message = "Unauthorized" });
        return context.Response.WriteAsync(result);
    };
});

builder.Services.AddScoped<RegisterCommandHandler>();
builder.Services.AddScoped<LoginQueryHandler>();


builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.Configure<AuthSettings>(builder.Configuration.GetSection("AuthSettings"));


builder.Services.AddScoped<IVisitRepository, VisitRepository>();
builder.Services.AddScoped<RegisterVisitCommandHandler>();
builder.Services.AddScoped<GetMonthlyRevenueQueryHandler>();

builder.Services.AddScoped<GetNewPatientsStatsQueryHandler>();
builder.Services.AddScoped<GetVisitsQueryHandler>();
builder.Services.AddScoped<GetVisitsStatsQueryHandler>();
builder.Services.AddScoped<GetCommonDiseasesStatsQueryHandler>();
builder.Services.AddScoped<GetDoctorsOccupancyQueryHandler>();
builder.Services.AddScoped<GetCommonDiseasesStatsQueryHandler>();
builder.Services.AddScoped<IPatientRepository, PatientRepository>();
builder.Services.AddScoped<RegisterPatientCommandHandler>();
builder.Services.AddScoped<UpdateContactCommandHandler>();
builder.Services.AddScoped<GetPatientHistoryQueryHandler>();
builder.Services.AddScoped<GetPatientPrescriptionsQueryHandler>();
builder.Services.AddScoped<GetPatientReferralsQueryHandler>();
builder.Services.AddScoped<GetPatientRecommendationsQueryHandler>();
builder.Services.AddScoped<GetChildrenQueryHandler>();
builder.Services.AddScoped<IMedicalRecordRepository, MedicalRecordRepository>();
builder.Services.AddScoped<CreateMedicalRecordCommandHandler>();
builder.Services.AddScoped<AddScanCommandHandler>();
builder.Services.AddScoped<AddDocumentCommandHandler>();
builder.Services.AddScoped<GetMedicalRecordQueryHandler>();
builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
builder.Services.AddScoped<GetDoctorCalendarQueryHandler>();
builder.Services.AddScoped<GetPatientCardQueryHandler>();
builder.Services.AddScoped<AddRecommendationCommandHandler>();
builder.Services.AddScoped<AddQuickNoteCommandHandler>();
builder.Services.AddScoped<IReceptionRepository, ReceptionRepository>();
builder.Services.AddScoped<RegisterPatientByPhoneCommandHandler>();
builder.Services.AddScoped<SearchPatientsQueryHandler>();
builder.Services.AddScoped<AddPaymentCommandHandler>();
builder.Services.AddScoped<AddInvoiceCommandHandler>();
builder.Services.AddScoped<GetDailyAdmissionsReportQueryHandler>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<GetMedicalServicesQueryHandler>();
builder.Services.AddScoped<AddOnlinePaymentCommandHandler>();
builder.Services.AddScoped<GetInvoicePdfQueryHandler>();
builder.Services.AddScoped<GetFinancialReportQueryHandler>();
builder.Services.AddScoped<IOrganizationRepository, OrganizationRepository>();
builder.Services.AddScoped<GetStaffQueryHandler>();
builder.Services.AddScoped<AddShiftCommandHandler>();
builder.Services.AddScoped<AddLeaveCommandHandler>();
builder.Services.AddScoped<GetShiftsQueryHandler>();
builder.Services.AddScoped<GetRoomsQueryHandler>();
builder.Services.AddScoped<GetRoomScheduleQueryHandler>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Account>>();

    await SDOPL.Infrastructure.Identity.DbSeeder.SeedRolesAsync(roleManager);
    await SDOPL.Infrastructure.Identity.DbSeeder.SeedAdminAsync(userManager);
}
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("AllowFrontend");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
