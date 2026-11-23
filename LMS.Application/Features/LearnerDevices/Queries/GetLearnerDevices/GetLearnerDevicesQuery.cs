using LMS.Application.Common.Models;
using LMS.Application.Features.LearnerDevices.DTOs;
using MediatR;

namespace LMS.Application.Features.LearnerDevices.Queries.GetLearnerDevices
{
    public class GetLearnerDevicesQuery
        : IRequest<Result<LearnerDevicesOverviewDto>>
    {
        public Guid LearnerId { get; set; }
    }
}
