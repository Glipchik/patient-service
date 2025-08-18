using PatientService.Business.Models;

namespace PatientService.Business.Interfaces;

public interface IPatientService
{
    Task<PatientModel?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IEnumerable<PatientModel>> GetAllAsync(CancellationToken ct);
    Task<IEnumerable<PatientModel>> GetByBirthdate(string comparator, DateOnly date, CancellationToken ct);
    Task<PatientModel> AddAsync(CreatePatientModel patient, CancellationToken ct);
    Task AddRangeAsync(IEnumerable<CreatePatientModel> patients, CancellationToken ct);
    Task<PatientModel> UpdateAsync(PatientModel patient, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}
