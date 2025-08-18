namespace PatientService.API.ViewModels;

using PatientService.Shared.Enums;

public record PatientViewModel
{
    public Guid Id { get; set; }
    public NameViewModel Name { get; set; } = new();
    public Gender Gender { get; set; }
    public DateOnly BirthDate { get; set; }
}
