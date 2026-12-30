using AutoMapper;
using ClinicManagementSystem.Application.DTOs.Doctors;
using ClinicManagementSystem.Domain.Entities;

namespace ClinicManagementSystem.Application.Profiles;

public class DoctorMappingProfile : Profile
{
    public DoctorMappingProfile()
    {
        CreateMap<Doctor, DoctorDto>()
            .ForMember(
                dest => dest.Title,
                opt => opt.MapFrom(src => src.Title.ToString()))
            .ForMember(
                dest => dest.ClinicName,
                opt => opt.MapFrom(src => src.Clinic.Name));

        CreateMap<CreateDoctorDto, Doctor>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.Clinic, opt => opt.Ignore())
            .AddTransform<string>(value => value.Trim());

        CreateMap<UpdateDoctorDto, Doctor>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.Clinic, opt => opt.Ignore())
            .AddTransform<string>(value => value.Trim());
    }
}