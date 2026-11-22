using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Courses.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Courses.Commands.Admin.AddCourseExpert
{
    public class AddCourseExpertCommandHandler
        : IRequestHandler<AddCourseExpertCommand, Result<CourseExpertDto>>
    {
        private const int CertificateFilePlace = (int)MediaKind.Document;

        private readonly ILmsDbContext _context;
        private readonly IFileValidator _fileValidator;
        private readonly IStringLocalizer<Messages> _localizer;

        public AddCourseExpertCommandHandler(
            ILmsDbContext context,
            IFileValidator fileValidator,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _fileValidator = fileValidator;
            _localizer = localizer;
        }

        public async Task<Result<CourseExpertDto>> Handle(
            AddCourseExpertCommand request,
            CancellationToken cancellationToken)
        {
            var uploadedFiles = new List<string>();

            foreach (var file in request.CertificateFiles ?? [])
            {
                var (uploaded, token) = await _fileValidator.UploadFile(
                    file, CertificateFilePlace, cancellationToken);
                if (!uploaded)
                {
                    await DeleteFilesAsync(uploadedFiles);
                    return Result<CourseExpertDto>.Failure(token, StatusCodes.Status400BadRequest);
                }

                uploadedFiles.Add(token);
            }

            var expert = CourseExpert.Create(
                request.CourseId,
                request.Name.Trim(),
                request.YearsOfExperience,
                Normalize(request.Education),
                Normalize(request.Contact)!,
                uploadedFiles);

            try
            {
                await _context.CourseExperts.AddAsync(expert, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                await DeleteFilesAsync(uploadedFiles);
                throw;
            }

            return Result<CourseExpertDto>.Success(
                CoursesMapper.ToExpertDto(expert),
                _localizer[LocalizationKeys.Courses.ExpertAddedSuccess].Value,
                StatusCodes.Status201Created);
        }

        private async Task DeleteFilesAsync(IEnumerable<string> fileNames)
        {
            foreach (var fileName in fileNames)
            {
                await _fileValidator.DeleteFile(fileName, CertificateFilePlace);
            }
        }

        private static string? Normalize(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }
}
