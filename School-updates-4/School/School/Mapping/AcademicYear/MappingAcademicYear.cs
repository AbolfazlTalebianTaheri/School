using AutoMapper;
using School.Api.Contracts.AcademicYear;
using School.Application.DTOs;

namespace School.Api.Mapping.AcademicYear
{
    public class MappingAcademicYear : Profile
    {
        public MappingAcademicYear()
        {
            CreateMap<CreateAcademicYearRequest, CreateAcademicYearDto>();
            CreateMap<AcademicYearDto, AcademicYearResponse>();
        }
    }
}
