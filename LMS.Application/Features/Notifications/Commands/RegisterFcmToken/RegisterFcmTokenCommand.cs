using System.Text.Json.Serialization;
using LMS.Application.Common.Models;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.Notifications.Commands.RegisterFcmToken
{
    public class RegisterFcmTokenCommand : IRequest<Result<bool>>
    {
        public string FcmDeviceToken { get; set; } = string.Empty;
        public FcmPlatform? Platform { get; set; }

        [JsonIgnore]
        public string? DeviceId { get; set; }
    }
}
