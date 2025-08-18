using PatientService.Business.Models;

namespace PatientService.Business.Interfaces;

public interface IPatientService
{
    Task<PatientModel?> GetByIdAsync(Guid id);
    Task<IEnumerable<PatientModel>> GetAllAsync();
    Task<IEnumerable<PatientModel>> GetByBirthdate(string comparator, DateOnly date);
    Task<PatientModel> AddAsync(CreatePatientModel patient);
    Task<PatientModel> UpdateAsync(PatientModel patient);
    Task DeleteAsync(Guid id);
}
