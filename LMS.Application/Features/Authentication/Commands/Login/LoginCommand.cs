using System.Text.Json.Serialization;
using LMS.Application.Common.Models;
using LMS.Application.Features.Authentication.DTOs;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.Authentication.Commands.Login
{
    public class LoginCommand : IRequest<Result<AuthResponseDto>>
    {
        public LoginCommand() { }

        public LoginCommand(string email, string password)
        {
            Email = email;
            Password = password;
        }

        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? FcmDeviceToken { get; set; }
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
