using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Courses.Commands.Admin.DeleteLesson
{
    public class DeleteLessonCommandHandler : IRequestHandler<DeleteLessonCommand, Result<string>>
    {
        private readonly ILmsDbContext _context;
        private readonly IVideoValidator _videoValidator;
        private readonly IFileValidator _fileValidator;
        private readonly IImageValidator _imageValidator;
        private readonly IStringLocalizer<Messages> _localizer;

        public DeleteLessonCommandHandler(
            ILmsDbContext context,
            IVideoValidator videoValidator,
            IFileValidator fileValidator,
            IImageValidator imageValidator,
            IStringLocalizer<Messages> localizer)
        {
            _context = context;
            _videoValidator = videoValidator;
            _fileValidator = fileValidator;
            _imageValidator = imageValidator;
            _localizer = localizer;
        }

        public async Task<Result<string>> Handle(
            DeleteLessonCommand request,
            CancellationToken cancellationToken)
        {
            var lesson = await _context.Lessons
                .IgnoreQueryFilters()
                .Where(item => item.Id == request.Id)
                .Select(item => new { item.VideoUrl, item.StudyBookUrl })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Courses.LessonNotFound);

            await _context.Lessons
                .IgnoreQueryFilters()
                .Where(item => item.Id == request.Id)
                .ExecuteDeleteAsync(cancellationToken);

            await CoursesMediaCleanup.PurgeStoredFilesAsync(
                _videoValidator,
                _fileValidator,
                _imageValidator,
                new string?[] { lesson.VideoUrl, lesson.StudyBookUrl });

            var message = _localizer[LocalizationKeys.Courses.LessonDeletedSuccess].Value;
            return Result<string>.Success(message, message);
        }
    }
}
