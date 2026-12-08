using Microsoft.EntityFrameworkCore;
using UmoorSehat.Models;

namespace UmoorSehat.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<EmergencyContact> EmergencyContacts => Set<EmergencyContact>();
    public DbSet<MedicalIssue> MedicalIssues => Set<MedicalIssue>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<DoctorVisit> DoctorVisits => Set<DoctorVisit>();
    public DbSet<UmoorEvent> UmoorEvents => Set<UmoorEvent>();
    public DbSet<EventCustomField> EventCustomFields => Set<EventCustomField>();
    public DbSet<EventRegistration> EventRegistrations => Set<EventRegistration>();
    public DbSet<EventRegistrationFieldValue> EventRegistrationFieldValues => Set<EventRegistrationFieldValue>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasIndex(p => p.ItsNumber);
        });

        modelBuilder.Entity<DoctorVisit>(entity =>
        {
            entity.HasOne(v => v.Doctor)
                  .WithMany(d => d.DoctorVisits)
                  .HasForeignKey(v => v.DoctorId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(v => v.Patient)
                  .WithMany(p => p.DoctorVisits)
                  .HasForeignKey(v => v.PatientId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(v => v.MedicalIssue)
                  .WithMany(m => m.DoctorVisits)
                  .HasForeignKey(v => v.MedicalIssueId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(v => v.VisitDate);
            entity.HasIndex(v => v.RevisitDate);
            entity.HasIndex(v => v.ItsNumber);
        });

        modelBuilder.Entity<UmoorEvent>(entity =>
        {
            entity.HasOne(e => e.LeadDoctor)
                  .WithMany()
                  .HasForeignKey(e => e.LeadDoctorId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<EventCustomField>(entity =>
        {
            entity.HasOne(f => f.UmoorEvent)
                  .WithMany(e => e.CustomFields)
                  .HasForeignKey(f => f.UmoorEventId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<EventRegistration>(entity =>
        {
            entity.HasOne(r => r.UmoorEvent)
                  .WithMany(e => e.Registrations)
                  .HasForeignKey(r => r.UmoorEventId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(r => r.Patient)
                  .WithMany(p => p.EventRegistrations)
                  .HasForeignKey(r => r.PatientId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(r => r.ItsNumber);
        });

        modelBuilder.Entity<EventRegistrationFieldValue>(entity =>
        {
            entity.HasOne(fv => fv.EventRegistration)
                  .WithMany(r => r.CustomFieldValues)
                  .HasForeignKey(fv => fv.EventRegistrationId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
