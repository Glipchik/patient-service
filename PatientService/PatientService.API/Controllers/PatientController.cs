using Microsoft.AspNetCore.Mvc;
using PatientService.Business.Interfaces;
using PatientService.API.ViewModels;
using AutoMapper;
using PatientService.Business.Models;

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

        [HttpGet]
        public async Task<IEnumerable<PatientViewModel>> GetAll()
        {
            var patients = await _patientService.GetAllAsync();
            return _mapper.Map<IEnumerable<PatientViewModel>>(patients);
        }

        [HttpGet("{id:guid}")]
        public async Task<PatientViewModel> GetById(Guid id)
        {
            var patient = await _patientService.GetByIdAsync(id);
            return _mapper.Map<PatientViewModel>(patient);
        }

        [HttpPost]
        public async Task<PatientViewModel> Add(CreatePatientViewModel createPatientViewModel)
        {
            var patientModel = _mapper.Map<CreatePatientModel>(createPatientViewModel);

            _logger.LogInformation("Adding new patient with Name {Name}", patientModel.Name);
            var created = await _patientService.AddAsync(patientModel);
            return _mapper.Map<PatientViewModel>(created);
        }

        [HttpPut("{id:guid}")]
        public async Task<PatientViewModel> Update(Guid id, UpdatePatientViewModel updatePatientViewModel)
        {
            var patientModel = _mapper.Map<PatientModel>(updatePatientViewModel);
            patientModel.Id = id;

            _logger.LogInformation("Updating patient with ID {Id}", id);
            var updated = await _patientService.UpdateAsync(patientModel);
            return _mapper.Map<PatientViewModel>(updated);
        }

        [HttpDelete("{id:guid}")]
        public async Task Delete(Guid id)
        {
            await _patientService.DeleteAsync(id);
            _logger.LogInformation("Patient with ID {Id} deleted successfully.", id);
        }
    }
}
