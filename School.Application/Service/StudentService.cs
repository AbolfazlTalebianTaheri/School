using AutoMapper;
using School.Application.DTOs;
using School.Application.Interfaces;
using School.Application.Repository;
using School.Domain.Entitys;
using System;
using System.Collections.Generic;
using System.Text;

namespace School.Application.Service
{
    public class StudentService(IStudentRepository studentRepository, IMapper mapper, ICacheService cacheService)
    {
        public async Task CreateAsync(StudentDto entity, CancellationToken cancellationToken = default)
        {
            var existing = await GetAllAsync(cancellationToken);
            if (existing.Any(s => s.StudentCode == entity.StudentCode))
                throw new School.Domain.Exceptions.DuplicateStudentException("این کد دانش‌آموزی قبلاً ثبت شده است.");
            if (existing.Any(s => s.NationalCode == entity.NationalCode))
                throw new School.Domain.Exceptions.DuplicateStudentException("این کد ملی قبلاً برای دانش‌آموز دیگری ثبت شده است.");
            await studentRepository.CreateAsync(mapper.Map<Student>(entity), cancellationToken);
            await studentRepository.SaveChangeAsync(cancellationToken);
            await InvalidateCacheAsync(ct: cancellationToken);
        }

        public async Task DeleteAsync(ushort id, CancellationToken cancellationToken = default)
        {
            await studentRepository.DeleteAsync(id, cancellationToken);
            await studentRepository.SaveChangeAsync(cancellationToken);
            await InvalidateCacheAsync(id, cancellationToken);
        }

        public async Task<IReadOnlyList<StudentDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            const string cacheKey = "students:all";
            var cacheStudents = await cacheService.GetAsync<IReadOnlyList<StudentDto>>(cacheKey, cancellationToken);
            if (cacheStudents is not null) return cacheStudents;
            var students = mapper.Map<IReadOnlyList<StudentDto>>(await studentRepository.GetAllAsync(cancellationToken));
            await cacheService.SetAsync(cacheKey, students, TimeSpan.FromMinutes(10), cancellationToken);
            return students;
        }
        public async Task<StudentDto?> GetByIdAsync(ushort id, CancellationToken cancellationToken = default)
        {
            var cacheKey = $"students:{id}";
            var cacheStudent = await cacheService.GetAsync<StudentDto>(cacheKey, cancellationToken);
            if (cacheStudent is not null) return cacheStudent;
            var studentdto = mapper.Map<StudentDto?>(await studentRepository.GetByIdAsync(id, cancellationToken));
            if (studentdto is null)
                return null;
            await cacheService.SetAsync(cacheKey, studentdto, TimeSpan.FromMinutes(10), cancellationToken);
            return studentdto;
        }
        public async Task UpdateAsync(StudentDto entity, ushort id, CancellationToken cancellationToken = default)
        {
            await studentRepository.UpdateAsync(mapper.Map<Student>(entity), id, cancellationToken);
            await studentRepository.SaveChangeAsync(cancellationToken);
            await InvalidateCacheAsync(id, cancellationToken);
        }
        private async Task InvalidateCacheAsync(ushort? studentId = null, CancellationToken ct = default)
        {
            await cacheService.RemoveAsync("students:all", ct);
            if (studentId.HasValue)
                await cacheService.RemoveAsync($"students:{studentId}", ct);
        }
    }
}
