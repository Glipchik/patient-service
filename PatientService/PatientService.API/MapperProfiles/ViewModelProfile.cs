using AutoMapper;
using PatientService.API.ViewModels;
using PatientService.Business.Models;

namespace PatientService.API.MapperProfiles;

public class ViewModelProfile : Profile
{
    public ViewModelProfile()
    {
        CreateMap<PatientModel, PatientViewModel>();
        CreateMap<CreatePatientModel, PatientViewModel>();
        CreateMap<CreatePatientViewModel, CreatePatientModel>();
        CreateMap<UpdatePatientViewModel, PatientModel>();
        CreateMap<NameModel, NameViewModel>().ReverseMap();
    }
}