using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using PatientsApi.Entidades;
using System.Security.AccessControl;

namespace PatientsApi
{
    public class ApplicationDbContext : DbContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IHttpContextAccessor httpContextAccessor) : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Patient>(entity =>
            {
                entity.HasKey(p => p.PatientId);

                entity.Property(p => p.PatientId)
                    .ValueGeneratedOnAdd();

                entity.Property(p => p.DocumentType)
                    .IsRequired()
                    .HasMaxLength(10);

                entity.Property(p => p.DocumentNumber)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.HasIndex(p => new { p.DocumentType, p.DocumentNumber })
                    .IsUnique();

                entity.Property(p => p.FirstName)
                    .IsRequired()
                    .HasMaxLength(80);

                entity.Property(p => p.LastName)
                    .IsRequired()
                    .HasMaxLength(80);

                entity.Property(p => p.BirthDate)
                    .HasColumnType("date")
                    .IsRequired();

                entity.Property(p => p.PhoneNumber)
                    .HasMaxLength(20);

                entity.Property(p => p.Email)
                    .HasMaxLength(120);

                entity.Property(p => p.CreatedAt)
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(p => p.RowVersion)
                    .IsRowVersion()
                    .IsConcurrencyToken();
            });

            modelBuilder.Entity<Auditlog>(entity =>
            {
                entity.HasKey(a => a.AuditlogId);

                entity.Property(e => e.AuditlogId)
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Entity)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(e => e.EntityId)
                    .IsRequired();

                entity.Property(e => e.Action)
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(e => e.Username)
                    .HasMaxLength(80)
                    .IsRequired();

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("SYSUTCDATETIME()")
                    .IsRequired();
            });
        }

        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<Auditlog> Auditlogs => Set<Auditlog>();
    }
}
