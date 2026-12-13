using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using School.Application.InterFaces;
using School.Application.Mapper;
using School.Application.Repository;
using School.Application.Service;
using School.Application.Service.Auth;
using School.Domain.Entitys;
using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Text;

namespace School.Application
{
    public static class DependencyInjection
    {
        public static void AddAplication(this IServiceCollection services)
        {
            services.AddAutoMapper(autoMapper => { }, typeof(MappingProfile).Assembly);
            services.AddScoped<StudentService>();
            services.AddScoped<UserService>();
            services.AddScoped<AttendanceService>();
            services.AddScoped<LessonService>();
            services.AddScoped<AuthService>();
            services.AddScoped<LoginService>();
            services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
            services.AddScoped<ITeachingClassService, TeachingClassService>();
            services.AddScoped<AcademicYearService>();
            //services.AddScoped<ExceptionLogService>();
        }
    }
}
