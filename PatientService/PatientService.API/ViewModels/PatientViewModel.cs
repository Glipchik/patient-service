namespace PatientService.API.ViewModels;

using PatientService.Business.Models;
using PatientService.Shared.Enums;

public record PatientViewModel
{
    public Guid Id { get; set; }
    public NameModel Name { get; set; } = new();
    public Gender Gender { get; set; }
    public DateTime BirthDate { get; set; }

    public bool IsActive { get; set; }
}
