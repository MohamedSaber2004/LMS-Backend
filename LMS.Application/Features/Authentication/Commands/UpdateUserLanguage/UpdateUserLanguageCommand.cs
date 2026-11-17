using LMS.Application.Common.Models;
using LMS.Domain.Enums;
using MediatR;

namespace LMS.Application.Features.Authentication.Commands.UpdateUserLanguage
{
    public class UpdateUserLanguageCommand : IRequest<Result<string>>
    {
        public Language Language { get; set; }
    }
}
