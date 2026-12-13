using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.LandingPage.DTOs;
using LMS.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.LandingPage.Commands.ManageItems
{
    // Statistics
    public class CreateStatisticCommand : IRequest<Result<StatisticDto>>
    {
        public string Label { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public int DisplayOrder { get; set; }
    }

    public class CreateStatisticCommandHandler : IRequestHandler<CreateStatisticCommand, Result<StatisticDto>>
    {
        private readonly ILmsDbContext _context;
        public CreateStatisticCommandHandler(ILmsDbContext context) => _context = context;

        public async Task<Result<StatisticDto>> Handle(CreateStatisticCommand request, CancellationToken cancellationToken)
        {
            var entity = new LandingPageStatistic
            {
                Label = request.Label,
                Value = request.Value,
                Icon = request.Icon,
                DisplayOrder = request.DisplayOrder
            };
            _context.LandingPageStatistics.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return Result<StatisticDto>.Success(new StatisticDto
            {
                Id = entity.Id,
                Label = entity.Label,
                Value = entity.Value,
                Icon = entity.Icon,
                DisplayOrder = entity.DisplayOrder
            });
        }
    }

    public class DeleteStatisticCommand : IRequest<Result<bool>>
    {
        public Guid Id { get; set; }
    }

    public class DeleteStatisticCommandHandler : IRequestHandler<DeleteStatisticCommand, Result<bool>>
    {
        private readonly ILmsDbContext _context;
        public DeleteStatisticCommandHandler(ILmsDbContext context) => _context = context;

        public async Task<Result<bool>> Handle(DeleteStatisticCommand request, CancellationToken cancellationToken)
        {
            var entity = await _context.LandingPageStatistics.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if (entity == null) return Result<bool>.Failure(new Dictionary<string, string[]> { { "Id", new[] { "Statistic not found." } } });
            _context.LandingPageStatistics.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true);
        }
    }

    // Features
    public class CreateFeatureCommand : IRequest<Result<FeatureDto>>
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public int DisplayOrder { get; set; }
    }

    public class CreateFeatureCommandHandler : IRequestHandler<CreateFeatureCommand, Result<FeatureDto>>
    {
        private readonly ILmsDbContext _context;
        public CreateFeatureCommandHandler(ILmsDbContext context) => _context = context;

        public async Task<Result<FeatureDto>> Handle(CreateFeatureCommand request, CancellationToken cancellationToken)
        {
            var entity = new LandingPageFeature
            {
                Title = request.Title,
                Description = request.Description,
                Icon = request.Icon,
                DisplayOrder = request.DisplayOrder
            };
            _context.LandingPageFeatures.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return Result<FeatureDto>.Success(new FeatureDto
            {
                Id = entity.Id,
                Title = entity.Title,
                Description = entity.Description,
                Icon = entity.Icon,
                DisplayOrder = entity.DisplayOrder
            });
        }
    }

    public class DeleteFeatureCommand : IRequest<Result<bool>>
    {
        public Guid Id { get; set; }
    }

    public class DeleteFeatureCommandHandler : IRequestHandler<DeleteFeatureCommand, Result<bool>>
    {
        private readonly ILmsDbContext _context;
        public DeleteFeatureCommandHandler(ILmsDbContext context) => _context = context;

        public async Task<Result<bool>> Handle(DeleteFeatureCommand request, CancellationToken cancellationToken)
        {
            var entity = await _context.LandingPageFeatures.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if (entity == null) return Result<bool>.Failure(new Dictionary<string, string[]> { { "Id", new[] { "Feature not found." } } });
            _context.LandingPageFeatures.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true);
        }
    }

    // How It Works
    public class CreateHowItWorksStepCommand : IRequest<Result<HowItWorksStepDto>>
    {
        public int StepNumber { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Icon { get; set; }
        public int DisplayOrder { get; set; }
    }

    public class CreateHowItWorksStepCommandHandler : IRequestHandler<CreateHowItWorksStepCommand, Result<HowItWorksStepDto>>
    {
        private readonly ILmsDbContext _context;
        public CreateHowItWorksStepCommandHandler(ILmsDbContext context) => _context = context;

        public async Task<Result<HowItWorksStepDto>> Handle(CreateHowItWorksStepCommand request, CancellationToken cancellationToken)
        {
            var entity = new LandingPageHowItWorksStep
            {
                StepNumber = request.StepNumber,
                Title = request.Title,
                Description = request.Description,
                Icon = request.Icon,
                DisplayOrder = request.DisplayOrder
            };
            _context.LandingPageHowItWorksSteps.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return Result<HowItWorksStepDto>.Success(new HowItWorksStepDto
            {
                Id = entity.Id,
                StepNumber = entity.StepNumber,
                Title = entity.Title,
                Description = entity.Description,
                Icon = entity.Icon,
                DisplayOrder = entity.DisplayOrder
            });
        }
    }

    public class DeleteHowItWorksStepCommand : IRequest<Result<bool>>
    {
        public Guid Id { get; set; }
    }

    public class DeleteHowItWorksStepCommandHandler : IRequestHandler<DeleteHowItWorksStepCommand, Result<bool>>
    {
        private readonly ILmsDbContext _context;
        public DeleteHowItWorksStepCommandHandler(ILmsDbContext context) => _context = context;

        public async Task<Result<bool>> Handle(DeleteHowItWorksStepCommand request, CancellationToken cancellationToken)
        {
            var entity = await _context.LandingPageHowItWorksSteps.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if (entity == null) return Result<bool>.Failure(new Dictionary<string, string[]> { { "Id", new[] { "Step not found." } } });
            _context.LandingPageHowItWorksSteps.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true);
        }
    }

    // Testimonials
    public class CreateTestimonialCommand : IRequest<Result<TestimonialDto>>
    {
        public string AuthorName { get; set; } = string.Empty;
        public string? AuthorRole { get; set; }
        public string? AuthorImageUrl { get; set; }
        public string Content { get; set; } = string.Empty;
        public int Rating { get; set; } = 5;
        public int DisplayOrder { get; set; }
    }

    public class CreateTestimonialCommandHandler : IRequestHandler<CreateTestimonialCommand, Result<TestimonialDto>>
    {
        private readonly ILmsDbContext _context;
        public CreateTestimonialCommandHandler(ILmsDbContext context) => _context = context;

        public async Task<Result<TestimonialDto>> Handle(CreateTestimonialCommand request, CancellationToken cancellationToken)
        {
            var entity = new LandingPageTestimonial
            {
                AuthorName = request.AuthorName,
                AuthorRole = request.AuthorRole,
                AuthorImageUrl = request.AuthorImageUrl,
                Content = request.Content,
                Rating = request.Rating,
                DisplayOrder = request.DisplayOrder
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

    public class DeleteTestimonialCommand : IRequest<Result<bool>>
    {
        public Guid Id { get; set; }
    }

    public class DeleteTestimonialCommandHandler : IRequestHandler<DeleteTestimonialCommand, Result<bool>>
    {
        private readonly ILmsDbContext _context;
        public DeleteTestimonialCommandHandler(ILmsDbContext context) => _context = context;

        public async Task<Result<bool>> Handle(DeleteTestimonialCommand request, CancellationToken cancellationToken)
        {
            var entity = await _context.LandingPageTestimonials.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if (entity == null) return Result<bool>.Failure(new Dictionary<string, string[]> { { "Id", new[] { "Testimonial not found." } } });
            _context.LandingPageTestimonials.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true);
        }
    }

    public class ApproveTestimonialCommand : IRequest<Result<bool>>
    {
        public Guid Id { get; set; }
    }

    public class ApproveTestimonialCommandHandler : IRequestHandler<ApproveTestimonialCommand, Result<bool>>
    {
        private readonly ILmsDbContext _context;
        public ApproveTestimonialCommandHandler(ILmsDbContext context) => _context = context;

        public async Task<Result<bool>> Handle(ApproveTestimonialCommand request, CancellationToken cancellationToken)
        {
            var entity = await _context.LandingPageTestimonials.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
            if (entity == null) return Result<bool>.Failure(new Dictionary<string, string[]> { { "Id", new[] { "Testimonial not found." } } });
            entity.IsApproved = true;
            await _context.SaveChangesAsync(cancellationToken);
            return Result<bool>.Success(true);
        }
    }
}
