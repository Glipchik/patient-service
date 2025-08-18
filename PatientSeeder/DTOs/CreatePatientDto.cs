using PatientSeeder.Enums;

namespace PatientSeeder.DTOs;

internal record CreatePatientDto
{
    public NameDto Name { get; set; } = new();
    public Gender Gender { get; set; }
    public DateOnly BirthDate { get; set; }
}
