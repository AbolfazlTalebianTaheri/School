using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using School.Application.Interfaces;
using School.Application.InterFaces;
using School.Application.Repository;
using School.Domain.Entitys;
using School.Infrastructure.Authentication;
using School.Infrastructure.Caching;
using School.Infrastructure.Persistencies.EfCore.PostgerSql;
using School.Infrastructure.Persistencies.EfCore.PostgerSql.Repository;
using School.Infrastructure.Persistencies.Mongo;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;

namespace School.Infrastructure
{
    public static class DependencyInjection
    {
        public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<SchoolDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("Postgres")));

            services.AddScoped<IStudentRepository, StudentRepository>();
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ILessonRepository, LessonRepository>();
            services.AddScoped<IAttendanceRepository, AttendanceRepository>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            services.Configure<RefreshTokenSettings>(configuration.GetSection("RefreshToken"));
            //services.AddMongo(configuration);
            services.AddPasswordHasherLifeTime();
            services.AddScoped<ITeachingClassRepository, TeachingClassRepository>();
            services.AddScoped<IClassEnrollmentRepository, ClassEnrollmentRepository>();
            services.AddScoped<IClassAttendanceRepository, ClassAttendanceRepository>();
            services.AddScoped<IAcademicYearRepository, AcademicYearRepository>();
            services.AddRedis(configuration);
            services.AddScoped<ICacheService, RedisCacheService>();
        }
        private static void AddPasswordHasherLifeTime(this IServiceCollection services)
        {
            services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
            services.AddScoped<IPasswordService, PasswordService>();
        }
        private static void AddMongo(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<MongoSetting>(configuration.GetSection(MongoSetting.SectionName));
            MongoMappingConfig.Register();
            services.AddSingleton<MongoContext>();
            services.AddScoped<IExceptionLogRepository, IExceptionLogRepository>();
        }
        private static void AddRedis(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration =
                    configuration.GetConnectionString("Redis");

                options.InstanceName = "School:";
            });
        }
    }
}
