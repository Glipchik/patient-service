using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PatientSeeder.DI;

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .Build();

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices(services => { services.AddDependencies(config); })
    .Build();

var patientSeeder = host.Services.GetRequiredService<PatientSeeder.Services.PatientSeeder>();
Console.WriteLine("Seeding patients...");
await patientSeeder.SeedPatients(ct: CancellationToken.None);
Console.WriteLine("Patients seeded successfully.");