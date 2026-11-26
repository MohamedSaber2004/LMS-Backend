using LMS.Application.Common.Models;
using LMS.Application.Features.Subscriptions.DTOs;
using MediatR;

namespace LMS.Application.Features.Subscriptions.Queries.ValidateCoupon
{
    public class ValidateCouponQuery : IRequest<Result<CouponValidationResultDto>>
    {
        public Guid PlanId { get; set; }
        public string CouponCode { get; set; } = string.Empty;
    }
}
