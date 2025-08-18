using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PatientService.API.Parsers;
using PatientService.API.ViewModels;
using PatientService.Business.Interfaces;
using PatientService.Business.Models;
using PatientService.DataAccess.Entities;

namespace PatientService.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PatientController : ControllerBase
    {
        private readonly IPatientService _patientService;
        private readonly IMapper _mapper;
        private readonly ILogger<PatientController> _logger;

        public PatientController(IPatientService patientService, IMapper mapper, ILogger<PatientController> logger)
        {
            _patientService = patientService;
            _mapper = mapper;
            _logger = logger;
        }

        /// <summary>
        /// Searches for patients based on their birthdate.
        /// Example: GET /Patient?birthdate=gt1990-01-01
        /// </summary>
        /// <param name="birthdate">Date search parameter with optional comparator prefix (e.g., 'gt', 'le').</param>
        [HttpGet]
        public async Task<IEnumerable<PatientViewModel>> GetPatientsByBirthdateAsync(CancellationToken ct, 
            [FromQuery] string? birthdate = null)
        {
            if (!string.IsNullOrEmpty(birthdate))
            {
                (string comparator, DateOnly date) = DateParameterParser.Parse(birthdate);

                var patients = await _patientService.GetByBirthdate(comparator, date, ct);
                return _mapper.Map<IEnumerable<PatientViewModel>>(patients);
            }

            var allPatients = await _patientService.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<PatientViewModel>>(allPatients);
        }

        [HttpGet("{id:guid}")]
        public async Task<PatientViewModel> GetById(Guid id, CancellationToken ct)
        {
            var patient = await _patientService.GetByIdAsync(id, ct);
            return _mapper.Map<PatientViewModel>(patient);
        }

        [HttpPost]
        public async Task<PatientViewModel> Add(CreatePatientViewModel createPatientViewModel, 
            CancellationToken ct)
        {
            var patientModel = _mapper.Map<CreatePatientModel>(createPatientViewModel);

            _logger.LogInformation("Adding new patient with Name {Name}", patientModel.Name);
            var created = await _patientService.AddAsync(patientModel, ct);
            return _mapper.Map<PatientViewModel>(created);
        }

        [HttpPost("batch")]
        public async Task AddRange(IEnumerable<CreatePatientViewModel> createPatientViewModels, 
            CancellationToken ct)
        {
            var patientModels = _mapper.Map<IEnumerable<CreatePatientModel>>(createPatientViewModels);
            _logger.LogInformation("Adding batch of {Count} patients", patientModels.Count());
            await _patientService.AddRangeAsync(patientModels, ct);
        }

        [HttpPut("{id:guid}")]
        public async Task<PatientViewModel> Update(Guid id, UpdatePatientViewModel updatePatientViewModel,
            CancellationToken ct)
        {
            var patientModel = _mapper.Map<PatientModel>(updatePatientViewModel);
            patientModel.Id = id;

            _logger.LogInformation("Updating patient with ID {Id}", id);
            var updated = await _patientService.UpdateAsync(patientModel, ct);
            return _mapper.Map<PatientViewModel>(updated);
        }

        [HttpDelete("{id:guid}")]
        public async Task Delete(Guid id, CancellationToken ct)
        {
            await _patientService.DeleteAsync(id, ct);
            _logger.LogInformation("Patient with ID {Id} deleted successfully.", id);
        }
    }
}
