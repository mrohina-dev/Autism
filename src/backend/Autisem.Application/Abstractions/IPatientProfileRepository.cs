using Autisem.Domain.Patients;

namespace Autisem.Application.Abstractions;

public interface IPatientProfileRepository
{
    Task AddAsync(PatientProfile patientProfile, CancellationToken cancellationToken);
    Task<PatientProfile?> GetAsync(Guid id, Guid tenantId, CancellationToken cancellationToken);
    IQueryable<PatientProfile> Query(Guid tenantId);
}

