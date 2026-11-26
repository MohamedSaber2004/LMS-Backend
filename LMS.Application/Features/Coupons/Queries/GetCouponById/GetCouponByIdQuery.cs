using LMS.Application.Common.Models;
using LMS.Application.Features.Coupons.DTOs;
using MediatR;

namespace LMS.Application.Features.Coupons.Queries.GetCouponById
{
    public class GetCouponByIdQuery : IRequest<Result<CouponDetailsDto>>
    {
        public Guid Id { get; set; }
    }
}
