using PatientService.Shared.Enums;

namespace PatientService.Business.Models;

public class CreatePatientModel
{
    public NameModel Name { get; set; } = new();
    public Gender Gender { get; set; }
    public DateTime BirthDate { get; set; }

    public bool IsActive { get; set; }
}
