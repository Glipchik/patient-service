using PatientService.Shared.Enums;
using PatientService.Shared.Interfaces.General;
using System.ComponentModel.DataAnnotations;

namespace PatientService.DataAccess.Entities;

public record Patient : ISoftDelete
{
    public Guid Id { get; set; }
    public Name Name { get; set; } = new();
    public Gender Gender { get; set; }
    public DateOnly BirthDate { get; set; }

    public bool IsActive { get; set; }
}

public record Name
{
    public string FirstName { get; set; } = null!;

    public string Family { get; set; } = null!;
}