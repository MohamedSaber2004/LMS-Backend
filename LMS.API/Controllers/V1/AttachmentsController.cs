using Asp.Versioning;
using LMS.API.Filters;
using LMS.API.Routes.V1;
using LMS.Application.Common.Models;
using LMS.Application.Common.Services;
using LMS.Application.Features.Attachment.Commands.AbortChunkedUpload;
using LMS.Application.Features.Attachment.Commands.CompleteChunkedUpload;
using LMS.Application.Features.Attachment.Commands.DownloadAttachment;
using LMS.Application.Features.Attachment.Commands.InitiateChunkedUpload;
using LMS.Application.Features.Attachment.Commands.UpdateAttachment;
using LMS.Application.Features.Attachment.Commands.UploadAttachment;
using LMS.Application.Features.Attachment.Commands.UploadChunk;
using LMS.Application.Features.Attachment.Commands.UploadMultipleAttachments;
using LMS.Application.Features.Attachment.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.API.Controllers.V1
{
    /// <summary>
    /// [Allowed Roles: Public (chunked upload for registration attachments) · Any authenticated user (everything else)]
    /// Upload, replace and download stored files (certificates, intro videos, avatars).
    /// Guest chunked uploads accept only certificate documents and intro videos.
    /// </summary>
    [ApiVersion("1.0")]
    [Route(ApiRoutes.Attachments.Base)]
    [Tags("Attachments")]
    // [Authorize]
    public class AttachmentsController : BaseController
    {
        /// <summary>
        /// Upload an attachment file to the server.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost(ApiRoutes.Attachments.Upload)]
        [Consumes("multipart/form-data")]
        [DisableRequestSizeLimit]
        [RequestFormLimits(MultipartBodyLengthLimit = 4294967295L)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> Upload([FromForm] UploadAttachmentCommand command, CancellationToken cancellationToken)
        {
            return FromResult(await Mediator.Send(command, cancellationToken));
        }

        /// <summary>
        /// Upload multiple attachment files to the server.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost(ApiRoutes.Attachments.UploadMultiple)]
        [Consumes("multipart/form-data")]
        [DisableRequestSizeLimit]
        [RequestFormLimits(MultipartBodyLengthLimit = 4294967295L)]
        [ProducesResponseType(typeof(ApiResponse<List<string>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<List<string>>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> UploadMultiple([FromForm] UploadMultipleAttachmentsCommand command, CancellationToken cancellationToken)
        {
            return FromResult(await Mediator.Send(command, cancellationToken));
        }


        /// <summary>
        /// Update an existing attachment file on the server.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPost(ApiRoutes.Attachments.Update)]
        [Consumes("multipart/form-data")]
        [DisableRequestSizeLimit]
        [RequestFormLimits(MultipartBodyLengthLimit = 4294967295L)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> Update([FromForm] UpdateAttachmentCommand command, CancellationToken cancellationToken)
        {
            return FromResult(await Mediator.Send(command, cancellationToken));
        }

        /// <summary>
        /// Start a chunked upload session for a large file.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost(ApiRoutes.Attachments.InitiateChunkedUpload)]
        [ProducesResponseType(typeof(ApiResponse<ChunkedUploadSessionDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> InitiateChunkedUpload(
            [FromBody] InitiateChunkedUploadCommand command,
            CancellationToken cancellationToken)
        {
            return FromResult(await Mediator.Send(command, cancellationToken));
        }

        /// <summary>
        /// Upload a single chunk of a chunked upload session (raw binary body).
        /// </summary>
        /// <param name="uploadId"></param>
        /// <param name="index"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPut(ApiRoutes.Attachments.UploadChunk)]
        [Consumes("application/octet-stream")]
        [RequestSizeLimit(ChunkedUploadSettings.ChunkSizeBytes + 1024L)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult> UploadChunk(
            [FromRoute] Guid uploadId,
            [FromRoute] int index,
            CancellationToken cancellationToken)
        {
            var command = new UploadChunkCommand
            {
                UploadId = uploadId,
                Index = index,
                Length = Request.ContentLength ?? -1,
                Content = Request.Body
            };

            return FromResult(await Mediator.Send(command, cancellationToken));
        }

        /// <summary>
        /// Merge the uploaded chunks and store the final attachment file.
        /// </summary>
        /// <param name="uploadId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns>The stored file name, same format as the regular upload endpoint.</returns>
        [AllowAnonymous]
        [HttpPost(ApiRoutes.Attachments.CompleteChunkedUpload)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult> CompleteChunkedUpload(
            [FromRoute] Guid uploadId,
            CancellationToken cancellationToken)
        {
            return FromResult(await Mediator.Send(
                new CompleteChunkedUploadCommand { UploadId = uploadId }, cancellationToken));
        }

        /// <summary>
        /// Abort a chunked upload session and delete its uploaded chunks.
        /// </summary>
        /// <param name="uploadId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpDelete(ApiRoutes.Attachments.AbortChunkedUpload)]
        [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult> AbortChunkedUpload(
            [FromRoute] Guid uploadId,
            CancellationToken cancellationToken)
        {
            return FromResult(await Mediator.Send(
                new AbortChunkedUploadCommand { UploadId = uploadId }, cancellationToken));
        }

        /// <summary>
        /// Download an attachment file from the server.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpGet(ApiRoutes.Attachments.Download)]
        [Produces("application/octet-stream", "application/json")]
        [ProducesResponseType(typeof(Stream), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Download([FromQuery] DownloadAttachmentCommand command, CancellationToken cancellationToken)
        {
            var result = await Mediator.Send(command, cancellationToken);

            if (!result.IsSuccess || result.Data is null)
                return FromResult(result);

            var attachment = result.Data;
            return File(attachment.Content, attachment.ContentType, attachment.FileName);
        }
    }
}
