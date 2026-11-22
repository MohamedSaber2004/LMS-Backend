using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Courses.DTOs;
using LMS.Application.Localization;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Courses.Commands.Admin.UpdateCourseExpert
{
    public class UpdateCourseExpertCommandHandler
        : IRequestHandler<UpdateCourseExpertCommand, Result<CourseExpertDto>>
    {
        private const int CertificateFilePlace = (int)MediaKind.Document;

        private readonly ILmsDbContext _context;
        private readonly IFileValidator _fileValidator;
        private readonly IStringLocalizer<Messages> _localizer;

        public UpdateCourseExpertCommandHandler(
            ILmsDbContext context,
            IFileValidator fileValidator,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _fileValidator = fileValidator;
            _localizer = localizer;
        }

        public async Task<Result<CourseExpertDto>> Handle(
            UpdateCourseExpertCommand request,
            CancellationToken cancellationToken)
        {
            var expert = await _context.CourseExperts
                .Include(item => item.Certificates)
                .FirstOrDefaultAsync(item => item.Id == request.ExpertId, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Courses.ExpertNotFound);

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

            expert.Update(
                request.Name.Trim(),
                request.YearsOfExperience,
                Normalize(request.Education),
                Normalize(request.Contact)!);

            var removedFiles = expert.RemoveCertificates(request.RemovedCertificates ?? []);
            expert.AddCertificates(uploadedFiles);

            try
            {
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                await DeleteFilesAsync(uploadedFiles);
                throw;
            }

            await DeleteFilesAsync(removedFiles);

            return Result<CourseExpertDto>.Success(
                CoursesMapper.ToExpertDto(expert),
                _localizer[LocalizationKeys.Courses.ExpertUpdatedSuccess].Value);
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
