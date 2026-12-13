using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.Api.Constants;
using School.Api.Contracts;
using School.Api.Contracts.AcademicYear;
using School.Application.DTOs;
using School.Application.Service;

namespace School.Api.Controllers.V1
{
    [Authorize(Roles = "Admin")]
    public class AcademicYearController(AcademicYearService academicYearService, IMapper mapper) : BaseController
    {
        [HttpGet(AcademicYearUriConstants.GetAll)]
        public async Task<ApiResult<IReadOnlyList<AcademicYearResponse>>> GetAll(CancellationToken cancellationToken) =>
            ApiResult<IReadOnlyList<AcademicYearResponse>>.Succeeded(
                mapper.Map<IReadOnlyList<AcademicYearResponse>>(await academicYearService.GetAllAsync(cancellationToken)));

        [HttpPost(AcademicYearUriConstants.Create)]
        public async Task<ApiResult<AcademicYearResponse>> Create(CreateAcademicYearRequest request, CancellationToken cancellationToken)
        {
            var created = await academicYearService.CreateAsync(mapper.Map<CreateAcademicYearDto>(request), cancellationToken);
            return ApiResult<AcademicYearResponse>.Succeeded(mapper.Map<AcademicYearResponse>(created));
        }

        [HttpPut(AcademicYearUriConstants.SetCurrent)]
        public async Task<ApiResult> SetCurrent(ushort id, CancellationToken cancellationToken)
        {
            await academicYearService.SetCurrentAsync(id, cancellationToken);
            return ApiResult.NoContent();
        }

        [HttpDelete(AcademicYearUriConstants.Delete)]
        public async Task<ApiResult> Delete(ushort id, CancellationToken cancellationToken)
        {
            await academicYearService.DeleteAsync(id, cancellationToken);
            return ApiResult.NoContent();
        }
    }
}
