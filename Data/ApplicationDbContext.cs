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

    public DbSet<AppRole> AppRoles => Set<AppRole>();
    public DbSet<AppUser> AppUsers => Set<AppUser>();
    public DbSet<Menu> Menus => Set<Menu>();
    public DbSet<RoleMenu> RoleMenus => Set<RoleMenu>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AppRole>(entity =>
        {
            entity.ToTable("Roles");
            entity.HasIndex(r => r.Name).IsUnique();
        });

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("Users");
            entity.HasIndex(u => u.UserName).IsUnique();
        });

        modelBuilder.Entity<Menu>(entity =>
        {
            entity.ToTable("Menus");
            entity.HasIndex(m => m.Key).IsUnique();
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.ToTable("UserRoles");
            entity.HasIndex(x => new { x.UserId, x.RoleId }).IsUnique();
            entity.HasOne(x => x.User).WithMany(u => u.UserRoles)
                  .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Role).WithMany(r => r.UserRoles)
                  .HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<RoleMenu>(entity =>
        {
            entity.ToTable("RoleMenus");
            entity.HasIndex(x => new { x.RoleId, x.MenuId }).IsUnique();
            entity.HasOne(x => x.Role).WithMany(r => r.RoleMenus)
                  .HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Menu).WithMany(m => m.RoleMenus)
                  .HasForeignKey(x => x.MenuId).OnDelete(DeleteBehavior.Cascade);
        });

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
