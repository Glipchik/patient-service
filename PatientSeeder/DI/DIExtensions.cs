using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace PatientSeeder.DI;

public static class DIExtensions
{
    public static IServiceCollection AddDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("PatientService");
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException("Connection string 'PatientService' is not configured.");
        }

        services.AddHttpClient("PatientService", client =>
        {
            client.BaseAddress = new Uri(connectionString);
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        services.AddScoped<Services.PatientSeeder>();
        return services;
    }
}
