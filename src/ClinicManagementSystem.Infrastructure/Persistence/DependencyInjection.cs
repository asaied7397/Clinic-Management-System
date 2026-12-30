using ClinicManagementSystem.Infrastructure.Persistence;
using ClinicManagementSystem.Infrastructure.Persistence.SeedData;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ClinicManagementSystem.Application.Interfaces.Repositories;
using ClinicManagementSystem.Infrastructure.Repositories;

namespace ClinicManagementSystem.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString, bool seedDemoData)
    {
        services.AddDbContext<ClinicDbContext>(options =>
        {
            options.UseSqlServer(connectionString);
            if (seedDemoData)
            {
                options.UseSeeding((context, _) => ClinicSeeder.Seed(context));
                options.UseAsyncSeeding((context, _, ct) => ClinicSeeder.SeedAsync(context, ct));
            }
        });

        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IClinicRepository, ClinicRepository>();
        services.AddScoped<IDoctorRepository, DoctorRepository>();
        services.AddScoped<IPatientRepository, PatientRepository>();

        return services;
    }
}