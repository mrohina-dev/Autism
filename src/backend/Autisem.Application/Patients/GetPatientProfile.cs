using Autisem.Application.Abstractions;
using MediatR;

namespace Autisem.Application.Patients;

public sealed record GetPatientProfileQuery(Guid PatientProfileId) : IRequest<PatientProfileDto?>;

public sealed class GetPatientProfileHandler(
    ITenantContext tenantContext,
    IPatientProfileRepository repository) : IRequestHandler<GetPatientProfileQuery, PatientProfileDto?>
{
    public async Task<PatientProfileDto?> Handle(GetPatientProfileQuery request, CancellationToken cancellationToken)
    {
        var profile = await repository.GetAsync(request.PatientProfileId, tenantContext.TenantId, cancellationToken);
        return profile is null ? null : PatientProfileDto.From(profile);
    }
}

