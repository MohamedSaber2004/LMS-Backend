using System.Text.Json.Serialization;
using LMS.Application.Common.Models;
using LMS.Application.Features.Authentication.DTOs;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.Authentication.Commands.SignInWithGoogle
{
    public class SignInWithGoogleCommand : IRequest<Result<AuthResponseDto>>
    {
        public string Token { get; set; } = string.Empty;
        public string? DeviceToken { get; set; }
        public FcmPlatform? Platform { get; set; }

        [JsonIgnore]
        public string? DeviceId { get; set; }

        [JsonIgnore]
        public string? DeviceName { get; set; }

        [JsonIgnore]
        public string? DeviceType { get; set; }

        [JsonIgnore]
        public bool IsMobile { get; set; }
    }
}
