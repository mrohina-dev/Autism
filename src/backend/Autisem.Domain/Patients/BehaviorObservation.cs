using Autisem.Domain.Common;

namespace Autisem.Domain.Patients;

public sealed class BehaviorObservation : Entity
{
    private BehaviorObservation() { }

    private BehaviorObservation(Guid tenantId, Guid patientProfileId, string context, string antecedent, string behavior, string consequence, int intensity)
    {
        TenantId = tenantId;
        PatientProfileId = patientProfileId;
        Context = context;
        Antecedent = antecedent;
        Behavior = behavior;
        Consequence = consequence;
        Intensity = intensity;
    }

    public Guid PatientProfileId { get; private set; }
    public string Context { get; private set; } = string.Empty;
    public string Antecedent { get; private set; } = string.Empty;
    public string Behavior { get; private set; } = string.Empty;
    public string Consequence { get; private set; } = string.Empty;
    public int Intensity { get; private set; }

    public static BehaviorObservation Create(Guid tenantId, Guid patientProfileId, string context, string antecedent, string behavior, string consequence, int intensity)
    {
        if (intensity is < 1 or > 5) throw new ArgumentOutOfRangeException(nameof(intensity), "Intensity must be between 1 and 5.");

        return new BehaviorObservation(
            tenantId,
            patientProfileId,
            context.Trim(),
            antecedent.Trim(),
            behavior.Trim(),
            consequence.Trim(),
            intensity);
    }
}

