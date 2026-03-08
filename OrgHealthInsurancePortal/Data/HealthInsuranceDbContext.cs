using Microsoft.EntityFrameworkCore;
using OrgHealthInsurancePortal.Models;

namespace OrgHealthInsurancePortal.Data
{
    public class HealthInsuranceDbContext : DbContext
    {
        public HealthInsuranceDbContext(DbContextOptions<HealthInsuranceDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<HealthInsurancePlan> HealthInsurancePlans { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Dependent> Dependents { get; set; }
        public DbSet<EnrollmentDependent> EnrollmentDependents { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User entity configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserId);
                entity.HasIndex(e => e.EmployeeId).IsUnique();
                entity.HasIndex(e => e.OfficeEmail).IsUnique();
                entity.HasIndex(e => e.PersonalEmail).IsUnique();
            });

            // HealthInsurancePlan entity configuration
            modelBuilder.Entity<HealthInsurancePlan>(entity =>
            {
                entity.HasKey(e => e.PlanId);
                entity.HasIndex(e => e.PlanName).IsUnique();
            });

            // Enrollment entity configuration
            modelBuilder.Entity<Enrollment>(entity =>
            {
                entity.HasKey(e => e.EnrollmentId);
                entity.HasOne(e => e.User)
                    .WithMany(u => u.Enrollments)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Plan)
                    .WithMany(p => p.Enrollments)
                    .HasForeignKey(e => e.PlanId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Dependent entity configuration
            modelBuilder.Entity<Dependent>(entity =>
            {
                entity.HasKey(e => e.DependentId);
            });

            // EnrollmentDependent entity configuration
            modelBuilder.Entity<EnrollmentDependent>(entity =>
            {
                entity.HasKey(e => e.EnrollmentDependentId);
                entity.HasOne(e => e.Enrollment)
                    .WithMany(en => en.EnrollmentDependents)
                    .HasForeignKey(e => e.EnrollmentId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Dependent)
                    .WithMany(d => d.EnrollmentDependents)
                    .HasForeignKey(e => e.DependentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
