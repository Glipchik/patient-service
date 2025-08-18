using Microsoft.EntityFrameworkCore;
using PatientService.DataAccess.Configurations;
using PatientService.DataAccess.Converters;
using PatientService.DataAccess.Entities;
using PatientService.Shared.Interfaces.General;
using System.Linq.Expressions;

namespace PatientService.DataAccess;

public class PatientDbContext : DbContext
{
    public PatientDbContext(DbContextOptions<PatientDbContext> options) : base(options) 
    {
        Database.EnsureCreated();
    }

    public DbSet<Patient> Patients { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!typeof(ISoftDelete).IsAssignableFrom(entityType.ClrType))
                continue;

            var parameter = Expression.Parameter(entityType.ClrType, "entity");

            var isActiveProperty = Expression.Property(parameter, nameof(ISoftDelete.IsActive));

            var lambda = Expression.Lambda(isActiveProperty, parameter);

            modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
        }

        modelBuilder.ApplyConfiguration(new PatientConfiguration());
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {

        builder.Properties<DateOnly>()
            .HaveConversion<DateOnlyConverter>()
            .HaveColumnType("date");

        base.ConfigureConventions(builder);

    }
}
