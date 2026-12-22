using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Features.Invoices.Commands.CreateInvoice;
using LMS.Application.Features.Invoices.Commands.DeleteInvoice;
using LMS.Application.Features.Invoices.Commands.UpdateInvoice;
using LMS.Application.Features.Invoices.DTOs;
using LMS.Application.Features.Invoices.Queries.DownloadInvoicePdf;
using LMS.Application.Features.Invoices.Queries.GetAdminInvoices;
using LMS.Application.Features.Invoices.Queries.GetInvoiceById;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Admin · SubAdmin (per granted permission code)]
    /// Admin management of learner invoices and downloadable PDF generation.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Admin.Invoices.Base)]
    [Tags("Admin: Invoices")]
    [RoleAuthorize]
    public class AdminInvoicesController : BaseController
    {
        /// <summary>
        /// [Admin] List all invoices with optional filtering by learner, status, and search term.
        /// </summary>
        [HttpGet(ApiRoutes.Admin.Invoices.GetAll)]
        [RequirePermission(AdminPermission.InvoicesRead)]
        [ProducesResponseType(typeof(ApiResponse<PagginatedResult<InvoiceSummaryDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromQuery] GetAdminInvoicesQuery query, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(query, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// [Admin] Get full details of a single invoice by ID.
        /// </summary>
        [HttpGet(ApiRoutes.Admin.Invoices.GetById)]
        [RequirePermission(AdminPermission.InvoicesRead)]
        [ProducesResponseType(typeof(ApiResponse<InvoiceDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new GetInvoiceByIdQuery { Id = id }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// [Admin] Create a new invoice for a learner.
        /// </summary>
        [HttpPost(ApiRoutes.Admin.Invoices.Create)]
        [RequirePermission(AdminPermission.InvoicesAdd)]
        [ProducesResponseType(typeof(ApiResponse<InvoiceDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Create([FromBody] CreateInvoiceCommand command, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// [Admin] Update an existing invoice and recalculate its totals.
        /// </summary>
        [HttpPut(ApiRoutes.Admin.Invoices.Update)]
        [RequirePermission(AdminPermission.InvoicesUpdate)]
        [ProducesResponseType(typeof(ApiResponse<InvoiceDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(
            [FromRoute] Guid id,
            [FromBody] UpdateInvoiceCommand command,
            CancellationToken cancellationToken)
        {
            command.Id = id;
            var result = await Mediator.Send(command, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// [Admin] Soft-delete an invoice by ID.
        /// </summary>
        [HttpDelete(ApiRoutes.Admin.Invoices.Delete)]
        [RequirePermission(AdminPermission.InvoicesDelete)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new DeleteInvoiceCommand { Id = id }, cancellationToken);
            return FromResult(result);
        }

        /// <summary>
        /// [Admin] Generate and download the invoice PDF.
        /// </summary>
        [HttpGet(ApiRoutes.Admin.Invoices.Pdf)]
        [RequirePermission(AdminPermission.InvoicesRead)]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DownloadPdf([FromRoute] Guid id, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(new DownloadInvoicePdfQuery { Id = id }, cancellationToken);
            if (!result.IsSuccess || result.Data is null)
            {
                return FromResult(result);
            }

            return File(result.Data.Content, result.Data.ContentType, result.Data.FileName);
        }
    }
}
