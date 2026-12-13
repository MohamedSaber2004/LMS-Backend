using Asp.Versioning;
using LMS.Application.Common.Models;
using LMS.Application.Features.LandingPage.Commands.SubmitTestimonial;
using LMS.Application.Features.LandingPage.DTOs;
using LMS.Application.Features.LandingPage.Queries.GetLandingPage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/landing-page")]
    [Tags("Landing Page (Public)")]
    public class LandingPageController : BaseController
    {
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<LandingPageDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetLandingPage(CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetLandingPageQuery(), cancellationToken);
            return FromResult(result);
        }

        [HttpPost("testimonials")]
        [Authorize(Roles = "Learner,Instructor")]
        [ProducesResponseType(typeof(ApiResponse<TestimonialDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> SubmitTestimonial([FromBody] SubmitLearnerTestimonialCommand command, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }
    }
}
