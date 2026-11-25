using System.Text.Json.Serialization;
using LMS.Application.Common.Models;
using LMS.Application.Features.Authentication.DTOs;
using MediatR;

namespace LMS.Application.Features.Authentication.Commands.RefreshToken
{
    public class RefreshTokenCommand : IRequest<Result<AuthResponseDto>>
    {
        public RefreshTokenCommand() { }

        public RefreshTokenCommand(string refreshToken)
        {
            RefreshToken = refreshToken;
        }

        public string RefreshToken { get; set; } = string.Empty;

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
