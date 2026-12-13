using AutoMapper;
using School.Api.Contracts.TeachingClass;
using School.Application.DTOs;
using School.Application.DTOs.User;

namespace School.Api.Mapping.TeachingClass
{
    public class MappingTeachingClass : Profile
    {
        public MappingTeachingClass()
        {
            CreateMap<CreateTeachingClassRequest, CreateTeachingClassDto>();
            CreateMap<AddStudentsToClassRequest, AddStudentsToClassDto>();
            CreateMap<TeachingClassDto, TeachingClassResponse>();
            CreateMap<TeachingClassStudentDto, TeachingClassStudentResponse>();
            CreateMap<UserRsponseDto, TeacherResponse>();

            CreateMap<ClassAttendanceItemRequest, ClassAttendanceItemDto>();
            CreateMap<ClassAttendanceRowDto, ClassAttendanceRowResponse>();
            CreateMap<ClassAttendanceSheetDto, ClassAttendanceSheetResponse>();
            CreateMap<StudentClassAttendanceDto, StudentClassAttendanceResponse>();
        }
    }
}
