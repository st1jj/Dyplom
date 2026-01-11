using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SDOPL.Core.Domain.Entities;
using SDOPL.Infrastructure.Identity;
using System;
using System.Collections.Generic;

namespace SDOPL.Infrastructure.Persistence
{
    public class SDOPLDbContext : IdentityDbContext
    {
        public SDOPLDbContext(DbContextOptions<SDOPLDbContext> options) : base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Recommendation>(entity =>
            {
              
                entity.HasOne(r => r.Patient)
                      .WithMany()
                      .HasForeignKey(r => r.PatientId)
                      .OnDelete(DeleteBehavior.Cascade);

                
                entity.HasOne<Visit>()
                      .WithMany()
                      .HasForeignKey(r => r.VisitId)
                      .OnDelete(DeleteBehavior.NoAction); 
            });
        }
        public DbSet<Account> Accounts { get; set; }

        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<Visit> Visits => Set<Visit>();
        public DbSet<Prescription> Prescriptions => Set<Prescription>();
        public DbSet<Referral> Referrals => Set<Referral>();
        public DbSet<Recommendation> Recommendations => Set<Recommendation>();
        public DbSet<MedicalRecord> MedicalRecords => Set<MedicalRecord>();
        public DbSet<ElectronicDocument> ElectronicDocuments => Set<ElectronicDocument>();
        public DbSet<MedicalScan> MedicalScans => Set<MedicalScan>();
        public DbSet<DiseaseHistory> DiseaseHistories => Set<DiseaseHistory>();
        public DbSet<Allergy> Allergies => Set<Allergy>();
        public DbSet<MedicationHistory> MedicationHistories => Set<MedicationHistory>();
        public DbSet<Doctor> Doctors => Set<Doctor>();
        public DbSet<QuickNote> QuickNotes => Set<QuickNote>();
        public DbSet<Shift> Shifts => Set<Shift>();
        public DbSet<Leave> Leaves => Set<Leave>();
        public DbSet<Room> Rooms => Set<Room>();
        public DbSet<StaffMember> StaffMembers => Set<StaffMember>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<MedicalService> MedicalServices => Set<MedicalService>();
        public DbSet<Invoice> Invoices => Set<Invoice>();
    }
}
