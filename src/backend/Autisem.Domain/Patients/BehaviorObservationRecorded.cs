using Autisem.Domain.Common;

namespace Autisem.Domain.Patients;

public sealed record BehaviorObservationRecorded(Guid PatientProfileId, Guid ObservationId, Guid TenantId) : IDomainEvent
{
    public DateTimeOffset OccurredAt { get; } = DateTimeOffset.UtcNow;
}

