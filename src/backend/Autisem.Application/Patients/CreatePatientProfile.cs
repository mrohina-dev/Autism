using Autisem.Application.Abstractions;
using Autisem.Domain.Patients;
using MediatR;

namespace Autisem.Application.Patients;

public sealed record CreatePatientProfileCommand(
    string DisplayName,
    DateOnly DateOfBirth,
    AutismSupportLevel SupportLevel) : IRequest<PatientProfileDto>;

public sealed class CreatePatientProfileHandler(
    ITenantContext tenantContext,
    IPatientProfileRepository repository,
    IUnitOfWork unitOfWork) : IRequestHandler<CreatePatientProfileCommand, PatientProfileDto>
{
    public async Task<PatientProfileDto> Handle(CreatePatientProfileCommand request, CancellationToken cancellationToken)
    {
        var profile = PatientProfile.Create(
            tenantContext.TenantId,
            request.DisplayName,
            request.DateOfBirth,
            request.SupportLevel);

        await repository.AddAsync(profile, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return PatientProfileDto.From(profile);
    }
}

