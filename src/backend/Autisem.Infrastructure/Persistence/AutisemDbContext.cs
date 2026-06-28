using Autisem.Application.Abstractions;
using Autisem.Domain.Patients;
using Microsoft.EntityFrameworkCore;

namespace Autisem.Infrastructure.Persistence;

public sealed class AutisemDbContext(DbContextOptions<AutisemDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<PatientProfile> PatientProfiles => Set<PatientProfile>();
    public DbSet<BehaviorObservation> BehaviorObservations => Set<BehaviorObservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PatientProfile>(builder =>
        {
            builder.ToTable("PatientProfiles");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.DisplayName).HasMaxLength(160).IsRequired();
            builder.Property(x => x.PrimaryCommunicationStyle).HasMaxLength(500);
            builder.Property(x => x.SensoryProfileSummary).HasMaxLength(2000);
            builder.HasQueryFilter(x => !x.IsDeleted);
            builder.HasIndex(x => new { x.TenantId, x.DisplayName });
        });

        modelBuilder.Entity<BehaviorObservation>(builder =>
        {
            builder.ToTable("BehaviorObservations");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Context).HasMaxLength(500);
            builder.Property(x => x.Antecedent).HasMaxLength(1000);
            builder.Property(x => x.Behavior).HasMaxLength(1000);
            builder.Property(x => x.Consequence).HasMaxLength(1000);
            builder.HasQueryFilter(x => !x.IsDeleted);
            builder.HasIndex(x => new { x.TenantId, x.PatientProfileId, x.CreatedAt });
        });
    }
}

