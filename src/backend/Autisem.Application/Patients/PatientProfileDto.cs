using Autisem.Domain.Patients;

namespace Autisem.Application.Patients;

public sealed record PatientProfileDto(
    Guid Id,
    string DisplayName,
    DateOnly DateOfBirth,
    AutismSupportLevel SupportLevel,
    string? PrimaryCommunicationStyle,
    string? SensoryProfileSummary)
{
    public static PatientProfileDto From(PatientProfile profile) =>
        new(
            profile.Id,
            profile.DisplayName,
            profile.DateOfBirth,
            profile.SupportLevel,
            profile.PrimaryCommunicationStyle,
            profile.SensoryProfileSummary);
}

