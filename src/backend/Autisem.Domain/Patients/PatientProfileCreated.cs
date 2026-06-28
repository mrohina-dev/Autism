using Autisem.Domain.Common;

namespace Autisem.Domain.Patients;

public sealed record PatientProfileCreated(Guid PatientProfileId, Guid TenantId) : IDomainEvent
{
    public DateTimeOffset OccurredAt { get; } = DateTimeOffset.UtcNow;
}

