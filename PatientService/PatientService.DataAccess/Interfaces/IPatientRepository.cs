using PatientService.DataAccess.Entities;

namespace PatientService.DataAccess.Interfaces;

public interface IPatientRepository
{
    Task<Patient?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IEnumerable<Patient>> GetAllAsync(CancellationToken ct);
    Task<IEnumerable<Patient>> GetByBirthdate(string comparator, DateOnly date, CancellationToken ct);
    Task<Patient> AddAsync(Patient patient, CancellationToken ct);
    Task AddRangeAsync(IEnumerable<Patient> patients, CancellationToken ct);
    Task<Patient> UpdateAsync(Patient patient, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}
