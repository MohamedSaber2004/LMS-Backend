using System.Reflection;
using System.Security.Claims;
using LMS.API.Controllers.V1;
using LMS.API.Filters;
using LMS.Application.Common.Security;
using LMS.Application.Localization;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Moq;
using Xunit;

namespace LMS.UnitTests
{
    public class AdminNotificationsControllerSecurityTests
    {
        [Fact]
        public void AdminNotificationsController_HasRoleAuthorizeAttribute_ForAdminAndSubAdmin()
        {
            var type = typeof(AdminNotificationsController);
            var roleAuthAttr = type.GetCustomAttribute<RoleAuthorizeAttribute>();

            Assert.NotNull(roleAuthAttr);

            var field = typeof(RoleAuthorizeAttribute).GetField("_roles", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.NotNull(field);

            var roles = (string[])field.GetValue(roleAuthAttr)!;
            Assert.Contains(nameof(UserType.Admin), roles);
            Assert.Contains(nameof(UserType.SubAdmin), roles);
            Assert.DoesNotContain(nameof(UserType.Learner), roles);
            Assert.DoesNotContain(nameof(UserType.Instructor), roles);
        }

        [Theory]
        [InlineData(nameof(AdminNotificationsController.Send), AdminPermission.NotificationsAdd)]
        [InlineData(nameof(AdminNotificationsController.GetAll), AdminPermission.NotificationsRead)]
        [InlineData(nameof(AdminNotificationsController.GetById), AdminPermission.NotificationsRead)]
        public void AdminNotificationsController_Endpoints_HaveCorrectRequirePermissionAttribute(
            string methodName,
            AdminPermission expectedPermission)
        {
            var type = typeof(AdminNotificationsController);
            var method = type.GetMethod(methodName);

            Assert.NotNull(method);

            var requirePermAttr = method.GetCustomAttribute<RequirePermissionAttribute>();
            Assert.NotNull(requirePermAttr);

            var field = typeof(RequirePermissionAttribute).GetField("_permission", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.NotNull(field);

            var permission = (AdminPermission)field.GetValue(requirePermAttr)!;
            Assert.Equal(expectedPermission, permission);
        }

        [Fact]
        public void RequirePermissionAttribute_Allows_SuperAdmin()
        {
            var filter = new RequirePermissionAttribute(AdminPermission.NotificationsRead);

            var user = new ClaimsPrincipal(new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.Role, nameof(UserType.Admin)) },
                "Bearer"));

            var context = CreateFilterContext(user);

            filter.OnAuthorization(context);

            Assert.Null(context.Result);
        }

        [Fact]
        public void RequirePermissionAttribute_Allows_SubAdmin_WithGrantedPermissionClaim()
        {
            var filter = new RequirePermissionAttribute(AdminPermission.NotificationsAdd);

            var user = new ClaimsPrincipal(new ClaimsIdentity(
                new[]
                {
                    new Claim(ClaimTypes.Role, nameof(UserType.SubAdmin)),
                    new Claim(PermissionCatalog.ClaimType, ((int)AdminPermission.NotificationsAdd).ToString())
                },
                "Bearer"));

            var context = CreateFilterContext(user);

            filter.OnAuthorization(context);

            Assert.Null(context.Result);
        }

        [Fact]
        public void RequirePermissionAttribute_Denies_SubAdmin_WithoutGrantedPermissionClaim()
        {
            var filter = new RequirePermissionAttribute(AdminPermission.NotificationsAdd);

            var user = new ClaimsPrincipal(new ClaimsIdentity(
                new[]
                {
                    new Claim(ClaimTypes.Role, nameof(UserType.SubAdmin)),
                    new Claim(PermissionCatalog.ClaimType, ((int)AdminPermission.NotificationsRead).ToString())
                },
                "Bearer"));

            var context = CreateFilterContext(user);

            filter.OnAuthorization(context);

            Assert.NotNull(context.Result);
            var objectResult = Assert.IsType<ObjectResult>(context.Result);
            Assert.Equal(StatusCodes.Status403Forbidden, objectResult.StatusCode);
        }

        [Fact]
        public void RequirePermissionAttribute_Denies_UnauthenticatedUser_With401()
        {
            var filter = new RequirePermissionAttribute(AdminPermission.NotificationsRead);

            var user = new ClaimsPrincipal(new ClaimsIdentity());

            var context = CreateFilterContext(user);

            filter.OnAuthorization(context);

            Assert.NotNull(context.Result);
            var objectResult = Assert.IsType<ObjectResult>(context.Result);
            Assert.Equal(StatusCodes.Status401Unauthorized, objectResult.StatusCode);
        }

        private static AuthorizationFilterContext CreateFilterContext(ClaimsPrincipal user)
        {
            var services = new ServiceCollection();

            var mockLocalizer = new Mock<IStringLocalizer<Messages>>();
            mockLocalizer.Setup(l => l[It.IsAny<string>()])
                .Returns((string key) => new LocalizedString(key, key));
            mockLocalizer.Setup(l => l[It.IsAny<string>(), It.IsAny<object[]>()])
                .Returns((string key, object[] args) => new LocalizedString(key, string.Format(key, args)));

            services.AddSingleton(mockLocalizer.Object);

            var httpContext = new DefaultHttpContext
            {
                User = user,
                RequestServices = services.BuildServiceProvider()
            };

            var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor());
            return new AuthorizationFilterContext(actionContext, new List<IFilterMetadata>());
        }
    }
}
