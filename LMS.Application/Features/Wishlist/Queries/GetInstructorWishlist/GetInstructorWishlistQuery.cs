using LMS.Application.Common.Models;
using LMS.Application.Features.Wishlist.DTOs;
using MediatR;

namespace LMS.Application.Features.Wishlist.Queries.GetInstructorWishlist
{
    public class GetInstructorWishlistQuery : IRequest<Result<IReadOnlyCollection<WishlistLearnerDto>>>
    {
    }
}
