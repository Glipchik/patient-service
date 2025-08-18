using Microsoft.EntityFrameworkCore;
using PatientService.DataAccess.Entities;
using PatientService.DataAccess.Interfaces;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace PatientService.DataAccess.Repositories;

public class PatientRepository : IPatientRepository
{
    private readonly PatientDbContext _context;

    public PatientRepository(PatientDbContext context)
    {
        _context = context;
    }

    public async Task<Patient?> GetByIdAsync(Guid id)
    {
        return await _context.Patients.FindAsync(id);
    }

    public async Task<IEnumerable<Patient>> GetAllAsync()
    {
        return await _context.Patients.ToListAsync();
    }

    public async Task<IEnumerable<Patient>> GetByBirthdate(string comparator, DateOnly date)
    {
        var query = _context.Patients.AsQueryable();

        query = comparator switch
        {
            "eq" => query.Where(p => p.BirthDate == date),
            "gt" => query.Where(p => p.BirthDate > date),
            "ge" => query.Where(p => p.BirthDate >= date),
            "lt" => query.Where(p => p.BirthDate < date),
            "le" => query.Where(p => p.BirthDate <= date),
            _ => query.Where(p => p.BirthDate == date)
        };

        return await query.ToListAsync();
    }

    public async Task<Patient> AddAsync(Patient patient)
    {
        patient.IsActive = true;
        var createdPatient = await _context.Patients.AddAsync(patient);
        await _context.SaveChangesAsync();

        return createdPatient.Entity;
    }

    public async Task<Patient> UpdateAsync(Patient patient)
    {
        patient.IsActive = true;
        _context.Patients.Update(patient);
        await _context.SaveChangesAsync();

        return patient;
    }

    public async Task DeleteAsync(Guid id)
    {
        var patient = await _context.Patients.FindAsync(id);

        if (patient != null)
        {
            patient.IsActive = false;
            _context.Patients.Update(patient);
            await _context.SaveChangesAsync();
        }
    }
}
