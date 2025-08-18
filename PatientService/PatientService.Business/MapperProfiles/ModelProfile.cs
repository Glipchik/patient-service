using AutoMapper;
using PatientService.Business.Models;
using PatientService.DataAccess.Entities;

namespace PatientService.Business.MapperProfiles;

public class ModelProfile : Profile
{
    public ModelProfile()
    {
        CreateMap<Patient, PatientModel>().ReverseMap();
        CreateMap<CreatePatientModel, Patient>();
        CreateMap<Name, NameModel>().ReverseMap();
    }
}
