using Autisem.Application.Patients;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Autisem.Api.Controllers;

[ApiController]
[Route("api/v1/patients")]
public sealed class PatientsController(ISender sender) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<PatientProfileDto>> Create(CreatePatientProfileCommand command, CancellationToken cancellationToken)
    {
        var profile = await sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(Get), new { patientId = profile.Id }, profile);
    }

    [HttpGet("{patientId:guid}")]
    public async Task<ActionResult<PatientProfileDto>> Get(Guid patientId, CancellationToken cancellationToken)
    {
        var profile = await sender.Send(new GetPatientProfileQuery(patientId), cancellationToken);
        return profile is null ? NotFound() : Ok(profile);
    }
}

