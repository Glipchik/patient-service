using PatientService.Shared.Enums;

namespace PatientService.Business.Models;

public class CreatePatientModel
{
    public NameModel Name { get; set; } = new();
    public Gender Gender { get; set; }
    public DateOnly BirthDate { get; set; }
}
