using PatientService.Business.Models;
using PatientService.Shared.Enums;

namespace PatientService.API.ViewModels
{
    public class UpdateViewModel
    {
        public NameModel Name { get; set; } = new();
        public Gender Gender { get; set; }
        public DateTime BirthDate { get; set; }

        public bool IsActive { get; set; }
    }
}
