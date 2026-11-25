using LMS.Application.Common.Models;
using LMS.Application.Features.LearnerDevices.DTOs;
using MediatR;

namespace LMS.Application.Features.LearnerDevices.Queries.GetAllLearnerDevices
{
    public class GetAllLearnerDevicesQuery : IRequest<Result<PagginatedResult<LearnerDeviceDto>>>
    {
        public Guid? LearnerId { get; set; }
        public string? Search { get; set; }
        public int PageNumber { get; set; } = PagginatedResult<LearnerDeviceDto>.DefaultPageNumber;
        public int PageSize { get; set; } = PagginatedResult<LearnerDeviceDto>.DefaultPageSize;
    }
}
