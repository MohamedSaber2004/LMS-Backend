using LMS.Application.Common.Models;
using LMS.Application.Features.Wishlist.DTOs;
using MediatR;

namespace LMS.Application.Features.Wishlist.Queries.GetMyWishlist
{
    public class GetMyWishlistQuery : IRequest<Result<IReadOnlyCollection<WishlistInstructorDto>>>
    {
    }
}
