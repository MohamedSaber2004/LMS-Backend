using LMS.Application.Common.Models;
using LMS.Application.Features.Home.DTOs;
using MediatR;

namespace LMS.Application.Features.Home.Queries.GetLearnerHome
{
    public class GetLearnerHomeQuery : IRequest<Result<LearnerHomeDto>>
    {
        public decimal? MaxPrice { get; set; }
    }
}
