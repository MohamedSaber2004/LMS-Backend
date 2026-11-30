using LMS.Application.Common.Models;
using LMS.Application.Features.TeacherDashboard.DTOs;
using MediatR;

namespace LMS.Application.Features.TeacherDashboard.Queries.GetDashboardOverview
{
    public class GetDashboardOverviewQuery : IRequest<Result<InstructorDashboardOverviewDto>>
    {
    }
}
