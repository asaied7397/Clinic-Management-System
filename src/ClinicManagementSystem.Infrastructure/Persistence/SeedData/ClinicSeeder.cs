using System.Text.Json;
using ClinicManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace ClinicManagementSystem.Infrastructure.Persistence.SeedData;

public static class ClinicSeeder
{
    private static List<Clinic> LoadClinics()
    {
        using var stream = typeof(ClinicSeeder).Assembly.GetManifestResourceStream("ClinicSeedData") ?? throw new InvalidOperationException("Clinic seed data file was not found.");
        return JsonSerializer.Deserialize<List<Clinic>>(stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? [];
    }

    public static void Seed(DbContext context)
    {
        if (context.Set<Clinic>().Any())
            return;

        context.Set<Clinic>().AddRange(LoadClinics());
        context.SaveChanges();
    }

    public static async Task SeedAsync(DbContext context, CancellationToken cancellationToken)
    {
        if (await context.Set<Clinic>().AnyAsync(cancellationToken))
            return;

        await context.Set<Clinic>().AddRangeAsync(LoadClinics(), cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
}