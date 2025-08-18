using PatientService.Shared.Enums;

namespace PatientService.API.ViewModels;

public class CreatePatientViewModel
{
    public NameViewModel Name { get; set; } = new();
    public Gender Gender { get; set; }
    public DateOnly BirthDate { get; set; }
}
