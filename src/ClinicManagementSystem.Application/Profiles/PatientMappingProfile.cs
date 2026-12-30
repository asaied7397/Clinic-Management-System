using AutoMapper;
using ClinicManagementSystem.Application.DTOs.Patients;
using ClinicManagementSystem.Domain.Entities;

namespace ClinicManagementSystem.Application.Profiles;

public class PatientMappingProfile : Profile
{
    public PatientMappingProfile()
    {
        CreateMap<Patient, PatientDto>()
            .ForMember(
                dest => dest.Gender,
                opt => opt.MapFrom(src => src.Gender.ToString()));

        CreateMap<CreatePatientDto, Patient>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .AddTransform<string>(
                value => value == null ? null! : value.Trim());

        CreateMap<UpdatePatientDto, Patient>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .AddTransform<string>(
                value => value == null ? null! : value.Trim());
    }
}