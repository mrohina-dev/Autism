using Autisem.Application.Abstractions;
using Autisem.Application.Patients;
using Autisem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<CreatePatientProfileCommand>());
builder.Services.AddDbContext<AutisemDbContext>(options => options.UseInMemoryDatabase("autisem-dev"));
builder.Services.AddScoped<IPatientProfileRepository, PatientProfileRepository>();
builder.Services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AutisemDbContext>());
builder.Services.AddScoped<ITenantContext, HttpTenantContext>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyHeader().AllowAnyMethod().WithOrigins("http://localhost:3000"));
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();
app.UseHttpsRedirection();
app.MapControllers();
app.Run();

public sealed class HttpTenantContext(IHttpContextAccessor accessor) : ITenantContext
{
    public Guid TenantId
    {
        get
        {
            var header = accessor.HttpContext?.Request.Headers["X-Tenant-Id"].FirstOrDefault();
            return Guid.TryParse(header, out var tenantId) ? tenantId : Guid.Parse("11111111-1111-1111-1111-111111111111");
        }
    }

    public string? UserId => accessor.HttpContext?.User.Identity?.Name;
}
