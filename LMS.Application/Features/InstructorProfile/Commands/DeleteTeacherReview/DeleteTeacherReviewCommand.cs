using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.InstructorProfile.Commands.DeleteTeacherReview
{
    public class DeleteTeacherReviewCommand : IRequest<Result<bool>>
    {
        public Guid InstructorId { get; set; }
        public Guid ReviewId { get; set; }
    }

    public class DeleteTeacherReviewCommandHandler
        : IRequestHandler<DeleteTeacherReviewCommand, Result<bool>>
    {
        private readonly ILmsDbContext _context;

        public DeleteTeacherReviewCommandHandler(ILmsDbContext context)
        {
            _context = context;
        }

        public async Task<Result<bool>> Handle(
            DeleteTeacherReviewCommand request,
            CancellationToken cancellationToken)
        {
            var review = await _context.SessionReviews
                .FirstOrDefaultAsync(
                    r => r.Id == request.ReviewId && r.InstructorId == request.InstructorId,
                    cancellationToken)
                ?? throw new NotFoundException("Review not found.");

            _context.SessionReviews.Remove(review);
            await _context.SaveChangesAsync(cancellationToken);

            var instructor = await _context.Instructors
                .FirstOrDefaultAsync(i => i.Id == request.InstructorId, cancellationToken);

            if (instructor is not null)
            {
                var remainingRatings = await _context.SessionReviews
                    .AsNoTracking()
                    .Where(r => r.InstructorId == request.InstructorId)
                    .Select(r => r.Rating)
                    .ToListAsync(cancellationToken);

                var count = remainingRatings.Count;
                var avg = count == 0 ? 0m : (decimal)remainingRatings.Average();
                instructor.RecalculateRating(count, avg);
                await _context.SaveChangesAsync(cancellationToken);
            }

            return Result<bool>.Success(true, "Review deleted successfully.");
        }
    }
}
