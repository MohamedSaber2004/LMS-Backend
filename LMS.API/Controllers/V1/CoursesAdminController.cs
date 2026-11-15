using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.CourseCategories.Commands.Admin.AddCourseCategory;
using LMS.Application.Features.CourseCategories.Commands.Admin.DeleteCourseCategory;
using LMS.Application.Features.CourseCategories.Commands.Admin.UpdateCourseCategory;
using LMS.Application.Features.CourseCategories.DTOs;
using LMS.Application.Features.CourseCategories.Queries.GetCourseCategories;
using LMS.Application.Features.Courses.Commands.Admin.AddCourse;
using LMS.Application.Features.Courses.Commands.Admin.AddLesson;
using LMS.Application.Features.Courses.Commands.Admin.AddQuizQuestion;
using LMS.Application.Features.Courses.Commands.Admin.AssignCourseInstructors;
using LMS.Application.Features.Courses.Commands.Admin.DeleteCourse;
using LMS.Application.Features.Courses.Commands.Admin.DeleteLesson;
using LMS.Application.Features.Courses.Commands.Admin.DeleteQuizQuestion;
using LMS.Application.Features.Courses.Commands.Admin.UpdateCourse;
using LMS.Application.Features.Courses.Commands.Admin.UpdateLesson;
using LMS.Application.Features.Courses.Commands.Admin.UpdateQuizQuestion;
using LMS.Application.Features.Courses.DTOs;
using LMS.Application.Features.Courses.Queries.Admin.GetAdminCourseById;
using LMS.Application.Features.Courses.Queries.Admin.GetAssignableInstructors;
using LMS.Application.Features.Courses.Queries.Admin.GetCoursesPagginated;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Admin · SubAdmin (per granted permission code)]
    /// Admin management of courses, published/unpublished lessons, quiz questions, and teacher assignments.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Courses.Base)]
    [Tags("Admin: Courses")]
    public class CoursesAdminController : BaseController
    {
        /// <summary>
        /// Get every course, unpublished ones included, with their published lesson counts.
        /// Filters by keyword, level and visibility.
        /// </summary>
        /// <param name="query"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.Courses.AdminCourses)]
        [RequirePermission(AdminPermission.CoursesRead)]
        [ProducesResponseType(typeof(ApiResponse<PagginatedResult<CourseListItemDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetCoursesPagginated(
            [FromQuery] GetCoursesPagginatedQuery query,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Get one course with its whole tree: lessons, their quiz questions and the correct
        /// answer of every question.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.Courses.AdminCourseById)]
        [RequirePermission(AdminPermission.CoursesRead)]
        [ProducesResponseType(typeof(ApiResponse<CourseAdminDetailDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCourseById(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetAdminCourseByIdQuery { Id = id }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Get every course category, hidden ones included, with the number of courses that
        /// still belong to each. Ordered by the admin-set order, then by name.
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.Courses.AdminCategories)]
        [RequirePermission(AdminPermission.CategoriesRead)]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<CourseCategoryDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetCategories(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetCourseCategoriesQuery(), cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Create a course category. Names are unique among the categories that still exist and
        /// order decides where the category sits in both the admin list and the learner filters.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost(ApiRoutes.Courses.AdminCategories)]
        [RequirePermission(AdminPermission.CategoriesAdd)]
        [ProducesResponseType(typeof(ApiResponse<CourseCategoryDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> AddCategory(
            [FromBody] AddCourseCategoryCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Update a category's name, order and visibility. Hiding a category keeps its courses
        /// but drops it from the learner filters and stops it being picked for new courses.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPut(ApiRoutes.Courses.AdminCategories)]
        [RequirePermission(AdminPermission.CategoriesUpdate)]
        [ProducesResponseType(typeof(ApiResponse<CourseCategoryDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateCategory(
            [FromBody] UpdateCourseCategoryCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Soft delete a category. A category that still has courses cannot be deleted; the
        /// message names how many, so move those courses first.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpDelete(ApiRoutes.Courses.AdminCategoryById)]
        [RequirePermission(AdminPermission.CategoriesDelete)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCategory(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new DeleteCourseCategoryCommand { Id = id }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Create a course. Levels are Beginner, Elementary, Intermediate and Advanced.
        /// The cover is optional: send coverFile (multipart) or coverUrl, a file always wins.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost(ApiRoutes.Courses.AdminCourses)]
        [RequirePermission(AdminPermission.CoursesAdd)]
        [Consumes("multipart/form-data")]
        [DisableRequestSizeLimit]
        [RequestFormLimits(MultipartBodyLengthLimit = 4294967295L)]
        [ProducesResponseType(typeof(ApiResponse<CourseListItemDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> AddCourse(
            [FromForm] AddCourseCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Update a course's title, description, level, order and visibility. Omitting both
        /// coverFile and coverUrl keeps the current cover; sending coverUrl empty removes it.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPut(ApiRoutes.Courses.AdminCourseById)]
        [RequirePermission(AdminPermission.CoursesUpdate)]
        [Consumes("multipart/form-data")]
        [DisableRequestSizeLimit]
        [RequestFormLimits(MultipartBodyLengthLimit = 4294967295L)]
        [ProducesResponseType(typeof(ApiResponse<CourseListItemDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateCourse(
            [FromRoute] Guid id,
            [FromForm] UpdateCourseCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Soft delete a course. A course that still holds lessons cannot be deleted; delete the
        /// lessons first.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpDelete(ApiRoutes.Courses.AdminCourseById)]
        [RequirePermission(AdminPermission.CoursesDelete)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCourse([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new DeleteCourseCommand { Id = id }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Create a lesson inside a course. Send the video either as videoFile (multipart) or as
        /// videoUrl; a file always wins over the link. studyBookFile is the optional summary
        /// document. Marking isFreeDemo keeps the lesson open to guests. The response carries the
        /// stored tokens; play the video from /files/{videoUrl}.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost(ApiRoutes.Courses.AdminLessons)]
        [RequirePermission(AdminPermission.CoursesAdd)]
        [Consumes("multipart/form-data")]
        [DisableRequestSizeLimit]
        [RequestFormLimits(MultipartBodyLengthLimit = 4294967295L)]
        [ProducesResponseType(typeof(ApiResponse<LessonAdminDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> AddLesson(
            [FromForm] AddLessonCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Update a lesson. Omitting both videoFile and videoUrl keeps the current video; sending
        /// studyBookUrl empty removes the study book, omitting the field keeps it. A new upload
        /// replaces and deletes the old file. Moving a lesson to another course is not supported;
        /// delete and recreate it instead.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPut(ApiRoutes.Courses.AdminLessonById)]
        [RequirePermission(AdminPermission.CoursesUpdate)]
        [Consumes("multipart/form-data")]
        [DisableRequestSizeLimit]
        [RequestFormLimits(MultipartBodyLengthLimit = 4294967295L)]
        [ProducesResponseType(typeof(ApiResponse<LessonAdminDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateLesson(
            [FromRoute] Guid id,
            [FromForm] UpdateLessonCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Soft delete a lesson. A lesson that still holds quiz questions cannot be deleted;
        /// delete the questions first.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpDelete(ApiRoutes.Courses.AdminLessonById)]
        [RequirePermission(AdminPermission.CoursesDelete)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteLesson([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new DeleteLessonCommand { Id = id }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Schedule or update a live session for a lesson in a live course. Automatically reserves seats for all enrolled learners.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost(ApiRoutes.Courses.AdminLessonSession)]
        [RequirePermission(AdminPermission.CoursesUpdate)]
        [ProducesResponseType(typeof(ApiResponse<LessonAdminDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ScheduleLessonSession(
            [FromRoute] Guid id,
            [FromBody] LMS.Application.Features.Courses.Commands.Admin.ScheduleLessonSession.ScheduleLessonSessionCommand command,
            CancellationToken cancellationToken)
        {
            command.LessonId = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Create a quiz question on a lesson with its options sent in the same body. Between 2
        /// and 10 options, exactly one of them correct.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost(ApiRoutes.Courses.AdminQuizQuestions)]
        [RequirePermission(AdminPermission.CoursesAdd)]
        [ProducesResponseType(typeof(ApiResponse<QuizQuestionAdminDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> AddQuizQuestion(
            [FromBody] AddQuizQuestionCommand command,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Update a quiz question. The options list replaces the current one in full, so the
        /// option identifiers change on every save.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPut(ApiRoutes.Courses.AdminQuizQuestionById)]
        [RequirePermission(AdminPermission.CoursesUpdate)]
        [ProducesResponseType(typeof(ApiResponse<QuizQuestionAdminDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateQuizQuestion(
            [FromRoute] Guid id,
            [FromBody] UpdateQuizQuestionCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Soft delete a quiz question together with its options.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpDelete(ApiRoutes.Courses.AdminQuizQuestionById)]
        [RequirePermission(AdminPermission.CoursesDelete)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteQuizQuestion([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new DeleteQuizQuestionCommand { Id = id }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// Replace the instructors assigned to a course. Sending an empty list removes every
        /// assignment; only approved, active instructors are accepted.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPut(ApiRoutes.Courses.AdminCourseInstructors)]
        [RequirePermission(AdminPermission.CoursesUpdate)]
        [ProducesResponseType(typeof(ApiResponse<IReadOnlyCollection<InstructorRefDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AssignCourseInstructors(
            [FromRoute] Guid id,
            [FromBody] AssignCourseInstructorsCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// List the instructors that can be assigned to a course, paginated and optionally
        /// filtered by a keyword matched against name and specialization.
        /// </summary>
        /// <param name="query"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.Courses.AdminAssignableInstructors)]
        [RequirePermission(AdminPermission.CoursesRead)]
        [ProducesResponseType(typeof(ApiResponse<PagginatedResult<InstructorRefDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetAssignableInstructors(
            [FromQuery] GetAssignableInstructorsQuery query,
            CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }
    }
}
