using AutoMapper;
using School.Application.DTOs;
using School.Application.Interfaces;
using School.Application.Repository;
using School.Domain.Entitys;

namespace School.Application.Service
{
    public class LessonService(ILessonRepository lessonRepository, IMapper mapper, ICacheService cacheService)
    {
        public async Task CreateAsync(LessonDto entity, CancellationToken cancellationToken = default)
        {
            await lessonRepository.CreateAsync(mapper.Map<Lesson>(entity), cancellationToken);
            await lessonRepository.SaveChangeAsync(cancellationToken);
            await InvalidateCacheAsync(ct: cancellationToken);
        }
        public async Task DeleteAsync(ushort id, CancellationToken cancellationToken = default)
        {
            await lessonRepository.DeleteAsync(id, cancellationToken);
            await lessonRepository.SaveChangeAsync(cancellationToken);
            await InvalidateCacheAsync(id ,cancellationToken);
        }
        public async Task<IReadOnlyList<LessonDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            const string cacheKey = "lessons:all";
            var lessonCache = await cacheService.GetAsync<IReadOnlyList<LessonDto>>(cacheKey, cancellationToken);
            if (lessonCache is not null)
                return lessonCache;
            var lessondto = mapper.Map<IReadOnlyList<LessonDto>>(await lessonRepository.GetAllAsync(cancellationToken));
            await cacheService.SetAsync(cacheKey, lessondto, TimeSpan.FromMinutes(30), cancellationToken);
            return lessondto;
        }
        public async Task<LessonDto?> GetByIdAsync(ushort id, CancellationToken cancellationToken = default)
        {
            var cacheKey = $"lessons:{id}";
            var lessonCache = await cacheService.GetAsync<LessonDto?>(cacheKey, cancellationToken);
            if (lessonCache is not null)
                return lessonCache;
            var lessondto = mapper.Map<LessonDto?>(await lessonRepository.GetByIdAsync(id, cancellationToken));
            if(lessondto is null) return null;
            await cacheService.SetAsync(cacheKey,lessondto, TimeSpan.FromMinutes(30), cancellationToken);
            return lessondto;
        }
        public async Task UpdateAsync(LessonDto entity, ushort id, CancellationToken cancellationToken = default)
        {
            await lessonRepository.UpdateAsync(mapper.Map<Lesson>(entity), id, cancellationToken);
            await lessonRepository.SaveChangeAsync(cancellationToken);
            await InvalidateCacheAsync(id, cancellationToken);
        }
        private async Task InvalidateCacheAsync(ushort? lessonId = null, CancellationToken ct = default)
        {
            await cacheService.RemoveAsync("lessons:all", ct);
            if (lessonId.HasValue)
                await cacheService.RemoveAsync($"lessons:{lessonId}", ct);
        }
    }
}
