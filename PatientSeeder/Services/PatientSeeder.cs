using Newtonsoft.Json;
using PatientSeeder.DTOs;
using PatientSeeder.Enums;
using System.Net.Mime;
using System.Text;

namespace PatientSeeder.Services;

internal class PatientSeeder
{
    private readonly HttpClient _client;

    public PatientSeeder(IHttpClientFactory httpClientFactory)
    {
        _client = httpClientFactory.CreateClient("PatientService");
    }

    public async Task SeedPatients(CancellationToken ct, int count = 100)
    {
        var patients = new List<CreatePatientDto>();
        for (int i = 0; i < count; i++)
        {
            Random random = new();
            int gender = random.Next(1, 3);
            int age = random.Next(1, 100);

            var patient = new CreatePatientDto
            {
                Name = new()
                {
                    FirstName = $"FirstName{i}",
                    Family = $"Family{i}"
                },
                Gender = (Gender)gender,
                BirthDate = DateOnly.FromDateTime(DateTime.Now.AddYears(-(100 - age)).AddDays(i)),
            };
            patients.Add(patient);
        }


        var content = new StringContent(JsonConvert.SerializeObject(patients), Encoding.UTF8,
            MediaTypeNames.Application.Json);
        await _client.PostAsync("patient/batch", content, ct);
    }
}
