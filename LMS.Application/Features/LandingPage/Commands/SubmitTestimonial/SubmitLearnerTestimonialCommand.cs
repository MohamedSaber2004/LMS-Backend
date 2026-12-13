using LMS.API.Services;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.LandingPage.DTOs;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.LandingPage.Commands.SubmitTestimonial
{
    public class SubmitLearnerTestimonialCommand : IRequest<Result<TestimonialDto>>
    {
        public string Content { get; set; } = string.Empty;
        public int Rating { get; set; } = 5;
    }

    public class SubmitLearnerTestimonialCommandHandler : IRequestHandler<SubmitLearnerTestimonialCommand, Result<TestimonialDto>>
    {
        private readonly ILmsDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        public SubmitLearnerTestimonialCommandHandler(ILmsDbContext context, ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;
        }

        public async Task<Result<TestimonialDto>> Handle(SubmitLearnerTestimonialCommand request, CancellationToken cancellationToken)
        {
            if (request.Rating < 1 || request.Rating > 5)
                return Result<TestimonialDto>.Failure(new Dictionary<string, string[]> { { "Rating", new[] { "Rating must be between 1 and 5." } } });

            var learner = await _context.Learners
                .Include(l => l.User)
                .FirstOrDefaultAsync(l => l.UserId == _currentUserService.UserId, cancellationToken);

            var instructor = learner == null
                ? await _context.Instructors
                    .Include(i => i.User)
                    .FirstOrDefaultAsync(i => i.UserId == _currentUserService.UserId, cancellationToken)
                : null;

            var fullName = learner?.User.FullName ?? instructor?.User.FullName;
            var authorRole = learner != null ? "Learner" : instructor != null ? "Instructor" : null;

            if (fullName == null || authorRole == null)
                return Result<TestimonialDto>.Failure(new Dictionary<string, string[]> { { "User", new[] { "User profile not found." } } });

            var alreadyReviewed = await _context.LandingPageTestimonials
                .AnyAsync(t => t.LearnerId == _currentUserService.UserId, cancellationToken);

            if (alreadyReviewed)
                return Result<TestimonialDto>.Failure(new Dictionary<string, string[]> { { "Testimonial", new[] { "You have already submitted a platform review." } } });

            var entity = new LandingPageTestimonial
            {
                LearnerId = _currentUserService.UserId,
                AuthorName = fullName,
                AuthorRole = authorRole,
                Content = request.Content,
                Rating = request.Rating,
                DisplayOrder = 0,
                IsApproved = false // Pending admin approval
            };

            _context.LandingPageTestimonials.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return Result<TestimonialDto>.Success(new TestimonialDto
            {
                Id = entity.Id,
                AuthorName = entity.AuthorName,
                AuthorRole = entity.AuthorRole,
                AuthorImageUrl = entity.AuthorImageUrl,
                Content = entity.Content,
                Rating = entity.Rating,
                DisplayOrder = entity.DisplayOrder
            });
        }
    }
}
