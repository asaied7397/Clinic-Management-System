using AutoMapper;
using ClinicManagementSystem.Application.DTOs.Clinics;
using ClinicManagementSystem.Domain.Entities;

namespace ClinicManagementSystem.Application.Profiles;

public class ClinicMappingProfile : Profile
{
    public ClinicMappingProfile()
    {
        CreateMap<Clinic, ClinicDto>();

        CreateMap<CreateClinicDto, Clinic>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.Ignore())
            .AddTransform<string>(value => value.Trim());

        CreateMap<UpdateClinicDto, Clinic>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.Ignore())
            .AddTransform<string>(value => value.Trim());
    }
}