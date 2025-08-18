namespace PatientSeeder.DTOs;

public record NameDto
{
    public string FirstName { get; set; } = null!;

    public string Family { get; set; } = null!;
}
