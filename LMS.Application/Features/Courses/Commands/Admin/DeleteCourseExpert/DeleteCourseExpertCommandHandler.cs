using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Localization;
using LMS.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Courses.Commands.Admin.DeleteCourseExpert
{
    public class DeleteCourseExpertCommandHandler
        : IRequestHandler<DeleteCourseExpertCommand, Result<string>>
    {
        private const int CertificateFilePlace = (int)MediaKind.Document;

        private readonly ILmsDbContext _context;
        private readonly IFileValidator _fileValidator;
        private readonly IStringLocalizer<Messages> _localizer;

        public DeleteCourseExpertCommandHandler(
            ILmsDbContext context,
            IFileValidator fileValidator,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _fileValidator = fileValidator;
            _localizer = localizer;
        }

        public async Task<Result<string>> Handle(
            DeleteCourseExpertCommand request,
            CancellationToken cancellationToken)
        {
            var expert = await _context.CourseExperts
                .Include(item => item.Certificates)
                .FirstOrDefaultAsync(item => item.Id == request.ExpertId, cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Courses.ExpertNotFound);

            var certificateFiles = expert.Certificates
                .Select(certificate => certificate.FileName)
                .ToArray();

            _context.CourseExperts.Remove(expert);

            await _context.SaveChangesAsync(cancellationToken);

            foreach (var fileName in certificateFiles)
            {
                await _fileValidator.DeleteFile(fileName, CertificateFilePlace);
            }

            var message = _localizer[LocalizationKeys.Courses.ExpertDeletedSuccess].Value;
            return Result<string>.Success(message, message);
        }
    }
}
