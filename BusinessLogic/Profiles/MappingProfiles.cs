using AutoMapper;
using BusinessLogic.Dtos.EmployeeDtos;
using DataAccess.Models.EmployeeModel;
using DataAccess.Models.Shared.Enums;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Profiles
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<Employee, EmployeeDto>()
                .ForMember(dest => dest.Gender,
                Options => Options.MapFrom(src => src.Gender))
                .ForMember(dest => dest.EmployeeType,
                Options => Options.MapFrom(src => src.EmployeeType))
                .ForMember(dest => dest.Department,
                Options => Options.MapFrom(src => (src.Department == null) ? null : src.Department.Name));

            CreateMap<Employee, EmployeeDetailsDto>()
                .ForMember(dest => dest.Gender,
                Options => Options.MapFrom(src => src.Gender))
                .ForMember(dest => dest.EmployeeType,
                Options => Options.MapFrom(src => src.EmployeeType))
                .ForMember(dest => dest.HiringDate,
                Options => Options.MapFrom(src => DateOnly.FromDateTime(src.HiringDate)))
              .ForMember(dest => dest.Department,
                Options => Options.MapFrom(src => (src.Department == null) ? null : src.Department.Name));

            CreateMap<CreateEmployeeDto, Employee>()
                .ForMember(dest=>dest.HiringDate,
                Options=>Options.MapFrom(src => src.HiringDate.ToDateTime(TimeOnly.MinValue)));

            CreateMap<UpdateEmployeeDto, Employee>()
                .ForMember(dest=>dest.HiringDate,
                Options=>Options.MapFrom(src=>src.HiringDate.ToDateTime(TimeOnly.MinValue)))
                .ForMember(dest => dest.ImageName,
                Options => Options.MapFrom(src => ((src.Image == null) ? null : src.Image.Name)));
        }
    }
}
