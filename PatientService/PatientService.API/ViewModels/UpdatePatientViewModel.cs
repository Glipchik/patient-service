using PatientService.Shared.Enums;

namespace PatientService.API.ViewModels
{
    public class UpdatePatientViewModel
    {
        public NameViewModel Name { get; set; } = new();
        public Gender Gender { get; set; }
        public DateOnly BirthDate { get; set; }
    }
}
