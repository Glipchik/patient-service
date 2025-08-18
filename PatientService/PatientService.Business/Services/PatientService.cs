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

    public async Task<PatientModel> AddAsync(CreatePatientModel patient)
    {
        var entity = _mapper.Map<Patient>(patient);

        return _mapper.Map<PatientModel>(await _patientRepository.AddAsync(entity));
    }

    public async Task DeleteAsync(Guid id)
    {
        await _patientRepository.DeleteAsync(id);
    }

    public async Task<IEnumerable<PatientModel>> GetAllAsync()
    {
        var patients = await _patientRepository.GetAllAsync();

        return _mapper.Map<IEnumerable<PatientModel>>(patients);
    }

    public async Task<IEnumerable<PatientModel>> GetByBirthdate(string comparator, DateOnly date)
    {
        var patients = await _patientRepository.GetByBirthdate(comparator, date);

        return _mapper.Map<IEnumerable<PatientModel>>(patients);
    }

    public async Task<PatientModel?> GetByIdAsync(Guid id)
    {
        var patient = await _patientRepository.GetByIdAsync(id);

        return _mapper.Map<PatientModel?>(patient);
    }

    public async Task<PatientModel> UpdateAsync(PatientModel patient)
    {
        var entity = _mapper.Map<Patient>(patient);

        return _mapper.Map<PatientModel>(await _patientRepository.UpdateAsync(entity));
    }
}
