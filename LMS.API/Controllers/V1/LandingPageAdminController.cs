using Asp.Versioning;
using LMS.API.Filters;
using LMS.Application.Common.Models;
using LMS.Application.Features.LandingPage.Commands.ManageItems;
using LMS.Application.Features.LandingPage.Commands.UpdateSectionOrder;
using LMS.Application.Features.LandingPage.Commands.UpsertFooter;
using LMS.Application.Features.LandingPage.Commands.UpsertHero;
using LMS.Application.Features.LandingPage.DTOs;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/admin/landing-page")]
    [RoleAuthorize]
    [Tags("Landing Page (Admin)")]
    public class LandingPageAdminController : BaseController
    {
        [HttpPut("hero")]
        [RequirePermission(AdminPermission.LandingPageUpdate)]
        [ProducesResponseType(typeof(ApiResponse<HeroDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpsertHero([FromBody] UpsertLandingPageHeroCommand command, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        [HttpPut("footer")]
        [RequirePermission(AdminPermission.LandingPageUpdate)]
        [ProducesResponseType(typeof(ApiResponse<FooterDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpsertFooter([FromBody] UpsertLandingPageFooterCommand command, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        [HttpPut("sections/order")]
        [RequirePermission(AdminPermission.LandingPageUpdate)]
        [ProducesResponseType(typeof(ApiResponse<List<SectionOrderDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateSectionOrder([FromBody] UpdateLandingPageSectionOrderCommand command, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        [HttpPost("features")]
        [RequirePermission(AdminPermission.LandingPageAdd)]
        [ProducesResponseType(typeof(ApiResponse<FeatureDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateFeature([FromBody] CreateFeatureCommand command, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        [HttpDelete("features/{id:guid}")]
        [RequirePermission(AdminPermission.LandingPageDelete)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteFeature(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new DeleteFeatureCommand { Id = id }, cancellationToken);
            return FromResult(result);
        }

        [HttpPost("how-it-works")]
        [RequirePermission(AdminPermission.LandingPageAdd)]
        [ProducesResponseType(typeof(ApiResponse<HowItWorksStepDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateHowItWorksStep([FromBody] CreateHowItWorksStepCommand command, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        [HttpDelete("how-it-works/{id:guid}")]
        [RequirePermission(AdminPermission.LandingPageDelete)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteHowItWorksStep(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new DeleteHowItWorksStepCommand { Id = id }, cancellationToken);
            return FromResult(result);
        }

        [HttpPost("testimonials")]
        [RequirePermission(AdminPermission.LandingPageAdd)]
        [ProducesResponseType(typeof(ApiResponse<TestimonialDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateTestimonial([FromBody] CreateTestimonialCommand command, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        [HttpPut("testimonials/{id:guid}/approve")]
        [RequirePermission(AdminPermission.LandingPageUpdate)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> ApproveTestimonial(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new ApproveTestimonialCommand { Id = id }, cancellationToken);
            return FromResult(result);
        }

        [HttpDelete("testimonials/{id:guid}")]
        [RequirePermission(AdminPermission.LandingPageDelete)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteTestimonial(Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new DeleteTestimonialCommand { Id = id }, cancellationToken);
            return FromResult(result);
        }
    }
}
