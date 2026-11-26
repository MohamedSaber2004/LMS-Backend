using LMS.Application.Common.Models;
using MediatR;

namespace LMS.Application.Features.Coupons.Commands.DeleteCoupon
{
    public class DeleteCouponCommand : IRequest<Result<string>>
    {
        public Guid Id { get; set; }
    }
}
