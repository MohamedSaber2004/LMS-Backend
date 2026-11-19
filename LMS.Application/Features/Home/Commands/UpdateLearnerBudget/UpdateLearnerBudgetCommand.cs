using LMS.Application.Common.Models;
using MediatR;

namespace LMS.Application.Features.Home.Commands.UpdateLearnerBudget
{
    public class UpdateLearnerBudgetCommand : IRequest<Result<decimal>>
    {
        public decimal MaxPrice { get; set; }
    }
}
