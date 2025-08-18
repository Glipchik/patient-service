using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace PatientService.DataAccess.DI;

public static class DataAccessDIExtensions
{
    public static IServiceCollection AddDataAccessDependencies(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<PatientDbContext>(options =>
            options.UseSqlServer(connectionString));
        return services;
    }
}
