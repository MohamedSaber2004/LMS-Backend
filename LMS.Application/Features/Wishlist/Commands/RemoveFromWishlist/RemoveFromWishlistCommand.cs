using LMS.Application.Common.Models;
using MediatR;

namespace LMS.Application.Features.Wishlist.Commands.RemoveFromWishlist
{
    public class RemoveFromWishlistCommand : IRequest<Result<string>>
    {
        public Guid InstructorId { get; set; }
    }
}
