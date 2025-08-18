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

    public async Task<Patient?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return await _context.Patients.FindAsync(id, ct);
    }

    public async Task<IEnumerable<Patient>> GetAllAsync(CancellationToken ct)
    {
        return await _context.Patients.ToListAsync(ct);
    }

    public async Task<IEnumerable<Patient>> GetByBirthdate(string comparator, DateOnly date, CancellationToken ct)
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

        return await query.ToListAsync(ct);
    }

    public async Task<Patient> AddAsync(Patient patient, CancellationToken ct)
    {
        patient.IsActive = true;
        var createdPatient = await _context.Patients.AddAsync(patient, ct);
        await _context.SaveChangesAsync(ct);

        return createdPatient.Entity;
    }

    public async Task AddRangeAsync(IEnumerable<Patient> patients, CancellationToken ct)
    {
        foreach (var patient in patients)
            patient.IsActive = true;
        await _context.Patients.AddRangeAsync(patients, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<Patient> UpdateAsync(Patient patient, CancellationToken ct)
    {
        patient.IsActive = true;
        _context.Patients.Update(patient);
        await _context.SaveChangesAsync(ct);

        return patient;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        var patient = await _context.Patients.FindAsync(id, ct);

        if (patient != null)
        {
            patient.IsActive = false;
            _context.Patients.Update(patient);
            await _context.SaveChangesAsync(ct);
        }
    }
}
