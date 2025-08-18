namespace PatientService.Shared.Interfaces.General;

public interface ISoftDelete
{
    public bool IsActive { get; set; }
}
