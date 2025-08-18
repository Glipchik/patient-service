using AutoMapper;
using PatientService.Business.Interfaces;
using PatientService.Business.Models;
using PatientService.DataAccess.Entities;
using PatientService.DataAccess.Interfaces;

namespace PatientService.Business.Services;

public class PatientService : IPatientService
{
    private readonly IPatientRepository _patientRepository;
    private readonly IMapper _mapper;

    public PatientService(IPatientRepository patientRepository, IMapper mapper)
    {
        _patientRepository = patientRepository;
        _mapper = mapper;
    }

    public async Task<PatientModel> AddAsync(CreatePatientModel patient, CancellationToken ct)
    {
        var entity = _mapper.Map<Patient>(patient);

        return _mapper.Map<PatientModel>(await _patientRepository.AddAsync(entity, ct));
    }

    public async Task AddRangeAsync(IEnumerable<CreatePatientModel> patients, CancellationToken ct)
    {
        var entities = _mapper.Map<IEnumerable<Patient>>(patients);
        await _patientRepository.AddRangeAsync(entities, ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct)
    {
        await _patientRepository.DeleteAsync(id, ct);
    }

    public async Task<IEnumerable<PatientModel>> GetAllAsync(CancellationToken ct)
    {
        var patients = await _patientRepository.GetAllAsync(ct);

        return _mapper.Map<IEnumerable<PatientModel>>(patients);
    }

    public async Task<IEnumerable<PatientModel>> GetByBirthdate(string comparator, DateOnly date, CancellationToken ct)
    {
        var patients = await _patientRepository.GetByBirthdate(comparator, date, ct);

        return _mapper.Map<IEnumerable<PatientModel>>(patients);
    }

    public async Task<PatientModel?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var patient = await _patientRepository.GetByIdAsync(id, ct);

        return _mapper.Map<PatientModel?>(patient);
    }

    public async Task<PatientModel> UpdateAsync(PatientModel patient, CancellationToken ct)
    {
        var entity = _mapper.Map<Patient>(patient);

        return _mapper.Map<PatientModel>(await _patientRepository.UpdateAsync(entity, ct));
    }
}
