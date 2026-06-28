using Autisem.Domain.Common;

namespace Autisem.Domain.Patients;

public sealed class PatientProfile : Entity
{
    private readonly List<BehaviorObservation> _behaviorObservations = [];

    private PatientProfile() { }

    private PatientProfile(Guid tenantId, string displayName, DateOnly dateOfBirth, AutismSupportLevel supportLevel)
    {
        TenantId = tenantId;
        DisplayName = displayName;
        DateOfBirth = dateOfBirth;
        SupportLevel = supportLevel;
        AddDomainEvent(new PatientProfileCreated(Id, tenantId));
    }

    public string DisplayName { get; private set; } = string.Empty;
    public DateOnly DateOfBirth { get; private set; }
    public AutismSupportLevel SupportLevel { get; private set; }
    public string? PrimaryCommunicationStyle { get; private set; }
    public string? SensoryProfileSummary { get; private set; }
    public IReadOnlyCollection<BehaviorObservation> BehaviorObservations => _behaviorObservations.AsReadOnly();

    public static PatientProfile Create(Guid tenantId, string displayName, DateOnly dateOfBirth, AutismSupportLevel supportLevel)
    {
        if (tenantId == Guid.Empty) throw new ArgumentException("Tenant is required.", nameof(tenantId));
        if (string.IsNullOrWhiteSpace(displayName)) throw new ArgumentException("Display name is required.", nameof(displayName));

        return new PatientProfile(tenantId, displayName.Trim(), dateOfBirth, supportLevel);
    }

    public void UpdateClinicalSummary(string? communicationStyle, string? sensoryProfileSummary)
    {
        PrimaryCommunicationStyle = communicationStyle?.Trim();
        SensoryProfileSummary = sensoryProfileSummary?.Trim();
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void RecordBehaviorObservation(string context, string antecedent, string behavior, string consequence, int intensity)
    {
        var observation = BehaviorObservation.Create(TenantId, Id, context, antecedent, behavior, consequence, intensity);
        _behaviorObservations.Add(observation);
        AddDomainEvent(new BehaviorObservationRecorded(Id, observation.Id, TenantId));
    }
}

