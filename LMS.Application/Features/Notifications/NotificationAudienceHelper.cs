using LMS.Application.Common.Interfaces;
using LMS.Domain.Entities;
using LMS.Domain.Enums;

namespace LMS.Application.Features.Notifications
{
    internal static class NotificationAudienceHelper
    {
        public static string? ResolveRoleName(NotificationAudience audience) => audience switch
        {
            NotificationAudience.AllUsers => null,
            NotificationAudience.SubAdmins => nameof(UserType.SubAdmin),
            NotificationAudience.Instructors => nameof(UserType.Instructor),
            NotificationAudience.Learners => nameof(UserType.Learner),
            _ => null
        };

        public static IQueryable<ApplicationUser> FilterEligibleUsers(
            ILmsDbContext context,
            IQueryable<ApplicationUser> users,
            NotificationAudience audience)
        {
            var query = users.Where(user => !user.IsDeleted && user.IsActive);

            if (audience == NotificationAudience.AllUsers)
            {
                return query.Where(user => !context.UserRoles.Any(userRole =>
                    userRole.UserId == user.Id
                    && context.Roles.Any(role => role.Id == userRole.RoleId && role.Name == nameof(UserType.Admin))));
            }

            var roleName = ResolveRoleName(audience);
            if (roleName is null)
            {
                return query;
            }

            return query.Where(user => context.UserRoles.Any(userRole =>
                userRole.UserId == user.Id
                && context.Roles.Any(role => role.Id == userRole.RoleId && role.Name == roleName)));
        }
    }
}
