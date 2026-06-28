using Autisem.Application.Abstractions;
using Autisem.Domain.Patients;
using Microsoft.EntityFrameworkCore;

namespace Autisem.Infrastructure.Persistence;

public sealed class PatientProfileRepository(AutisemDbContext dbContext) : IPatientProfileRepository
{
    public async Task AddAsync(PatientProfile patientProfile, CancellationToken cancellationToken) =>
        await dbContext.PatientProfiles.AddAsync(patientProfile, cancellationToken);

    public Task<PatientProfile?> GetAsync(Guid id, Guid tenantId, CancellationToken cancellationToken) =>
        dbContext.PatientProfiles
            .Include(x => x.BehaviorObservations)
            .FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tenantId, cancellationToken);

    public IQueryable<PatientProfile> Query(Guid tenantId) =>
        dbContext.PatientProfiles.Where(x => x.TenantId == tenantId);
}

