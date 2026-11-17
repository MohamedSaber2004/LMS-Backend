using LMS.Application.Common.Models;
using LMS.Application.Features.Courses.DTOs;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace LMS.Application.Features.Courses.Commands.Admin.UpdateCourse
{
    public class UpdateCourseCommand : IRequest<Result<CourseListItemDto>>
    {
        public Guid Id { get; set; }

        public Guid? CategoryId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public IFormFile? CoverFile { get; set; }

        public string? CoverUrl { get; set; }

        public CourseLevel Level { get; set; }

        public int Order { get; set; }

        public decimal Price { get; set; }

        public bool IsFreeTrialEnabled { get; set; } = true;

        public bool IsActive { get; set; } = true;
    }
}
