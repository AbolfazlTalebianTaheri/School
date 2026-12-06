using AutoMapper;
using School.Api.Contracts.TeachingClass;
using School.Application.DTOs;

namespace School.Api.Mapping.TeachingClass
{
    public class MappingTeachingClass : Profile
    {
        public MappingTeachingClass()
        {
            CreateMap<CreateTeachingClassRequest, CreateTeachingClassDto>();
            CreateMap<AddStudentToClassRequest, AddStudentToClassDto>();

            CreateMap<TeachingClassDto, TeachingClassResponse>();
            CreateMap<TeachingClassStudentDto, TeachingClassStudentResponse>();
        }
    }
}
