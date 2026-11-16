using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Localization;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LMS.Application.Features.Courses.Commands.Admin.DeleteCourse
{
    public class DeleteCourseCommandHandler : IRequestHandler<DeleteCourseCommand, Result<string>>
    {
        private readonly ILmsDbContext _context;
        private readonly IVideoValidator _videoValidator;
        private readonly IFileValidator _fileValidator;
        private readonly IImageValidator _imageValidator;
        private readonly IStringLocalizer<Messages> _localizer;

        public DeleteCourseCommandHandler(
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
            DeleteCourseCommand request,
            CancellationToken cancellationToken)
        {
            var course = await _context.Courses
                .IgnoreQueryFilters()
                .Where(item => item.Id == request.Id)
                .Select(item => new { item.CoverUrl })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new NotFoundException(LocalizationKeys.Courses.CourseNotFound);

            var lessonFiles = await _context.Lessons
                .IgnoreQueryFilters()
                .Where(item => item.CourseId == request.Id)
                .Select(item => new { item.VideoUrl, item.StudyBookUrl })
                .ToListAsync(cancellationToken);

            // Lessons, their quiz questions, options, progress, attempts, answers, enrollments and
            // instructor links all cascade in the database; these two point at the course with a NO
            // ACTION foreign key, so they have to go first.
            await _context.QuizAttempts
                .IgnoreQueryFilters()
                .Where(item => item.CourseId == request.Id)
                .ExecuteDeleteAsync(cancellationToken);

            await _context.QuizQuestions
                .IgnoreQueryFilters()
                .Where(item => item.CourseId == request.Id)
                .ExecuteDeleteAsync(cancellationToken);

            await _context.Courses
                .IgnoreQueryFilters()
                .Where(item => item.Id == request.Id)
                .ExecuteDeleteAsync(cancellationToken);

            var storedTokens = lessonFiles
                .SelectMany(item => new[] { item.VideoUrl, item.StudyBookUrl })
                .Append(course.CoverUrl);

            await CoursesMediaCleanup.PurgeStoredFilesAsync(
                _videoValidator,
                _fileValidator,
                _imageValidator,
                storedTokens);

            var message = _localizer[LocalizationKeys.Courses.CourseDeletedSuccess].Value;
            return Result<string>.Success(message, message);
        }
    }
}
