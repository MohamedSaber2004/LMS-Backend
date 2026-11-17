using LMS.Application.Common.Models;
using MediatR;

namespace LMS.Application.Features.Wishlist.Commands.AddToWishlist
{
    public class AddToWishlistCommand : IRequest<Result<string>>
    {
        public Guid InstructorId { get; set; }
    }
}
