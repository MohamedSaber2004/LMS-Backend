using LMS.Application.Common.Models;
using LMS.Application.Features.Courses.DTOs;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace LMS.Application.Features.Courses.Commands.Admin.UpdateCourseExpert
{
    public class UpdateCourseExpertCommand : IRequest<Result<CourseExpertDto>>
    {
        public Guid ExpertId { get; set; }

        public string Name { get; set; } = string.Empty;

        public int? YearsOfExperience { get; set; }

        public string? Education { get; set; }

        public string? Contact { get; set; }

        public List<string>? RemovedCertificates { get; set; }

        public List<IFormFile>? CertificateFiles { get; set; }
    }
}
