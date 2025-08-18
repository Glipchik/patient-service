using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using PatientService.DataAccess.Entities;

namespace PatientService.DataAccess.Interfaces;

public interface IPatientRepository
{
    Task<Patient?> GetByIdAsync(Guid id);
    Task<IEnumerable<Patient>> GetAllAsync();
    Task AddAsync(Patient patient);
    Task UpdateAsync(Patient patient);
    Task DeleteAsync(Guid id);
}
