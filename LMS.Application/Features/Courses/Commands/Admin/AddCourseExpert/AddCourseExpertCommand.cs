using LMS.Application.Common.Models;
using LMS.Application.Features.Courses.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace LMS.Application.Features.Courses.Commands.Admin.AddCourseExpert
{
    public class AddCourseExpertCommand : IRequest<Result<CourseExpertDto>>
    {
        public Guid CourseId { get; set; }

        public string Name { get; set; } = string.Empty;

        public int? YearsOfExperience { get; set; }

        public string? Education { get; set; }

        public string? Contact { get; set; }

        public List<IFormFile>? CertificateFiles { get; set; }
    }
}
