using ClinicManagementSystem.Infrastructure;
using ClinicManagementSystem.Application.Interfaces.Services;
using ClinicManagementSystem.Application.Services;
using ClinicManagementSystem.Application.Profiles;
using ClinicManagementSystem.API.ExceptionHandlers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Database connection string is missing.");
builder.Services.AddInfrastructure(connectionString, builder.Environment.IsDevelopment());
builder.Services.AddScoped<IClinicService, ClinicService>();
builder.Services.AddScoped<IDoctorService, DoctorService>();
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddProblemDetails();
builder.Services.AddAutoMapper(cfg => { }, typeof(ClinicMappingProfile).Assembly);

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();