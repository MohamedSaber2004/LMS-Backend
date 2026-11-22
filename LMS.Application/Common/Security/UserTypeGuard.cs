using LMS.Domain.Enums;
using System.Security.Claims;

namespace LMS.Application.Common.Security
{
    public static class UserTypeGuard
    {
        public static bool HasAccess(ClaimsPrincipal? user, params UserType[] required)
        {
            if (user?.Identity?.IsAuthenticated != true || required.Length == 0)
            {
                return false;
            }

            var userTypes = ReadUserTypes(user);
            if (userTypes is null)
            {
                return false;
            }

            foreach (var requiredType in required)
            {
                if (user.IsInRole(requiredType.ToString()))
                {
                    return true;
                }

                var typeValue = (int)requiredType;
                if (typeValue == 0 ? userTypes.Value == 0 : (userTypes.Value & typeValue) != 0)
                {
                    return true;
                }

                if (userTypes.Value == typeValue)
                {
                    return true;
                }
            }

            return false;
        }

        public static bool IsInstructorApproved(ClaimsPrincipal? user)
            => user?.FindFirst("IsInstructorApproved")?.Value == "true";

        public static bool CanUseChat(ClaimsPrincipal? user)
        {
            var userTypes = user is null ? null : ReadUserTypes(user);
            if (userTypes is null)
            {
                return false;
            }

            if (userTypes.Value == (int)UserType.Learner
                || (userTypes.Value & (int)UserType.Learner) != 0)
            {
                return true;
            }

            return (userTypes.Value & (int)UserType.Instructor) != 0 && IsInstructorApproved(user);
        }

        private static int? ReadUserTypes(ClaimsPrincipal user)
        {
            var claim = user.FindFirst("UserTypes")?.Value;
            return int.TryParse(claim, out var userTypes) ? userTypes : null;
        }
    }
}
