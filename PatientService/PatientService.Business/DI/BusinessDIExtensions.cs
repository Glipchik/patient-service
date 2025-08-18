using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PatientService.Business.Interfaces;
using PatientService.DataAccess.DI;

namespace PatientService.Business.DI;

public static class BusinessDIExtensions
{
    public static IServiceCollection AddBusinessDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDataAccessDependencies(configuration);

        services.AddScoped<IPatientService, Services.PatientService>();
        return services;
    }
}

