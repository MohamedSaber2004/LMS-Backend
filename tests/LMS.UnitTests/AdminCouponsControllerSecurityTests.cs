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
    public class AdminCouponsControllerSecurityTests
    {
        [Fact]
        public void AdminCouponsController_HasRoleAuthorizeAttribute()
        {
            var type = typeof(AdminCouponsController);
            var roleAuthAttr = type.GetCustomAttribute<RoleAuthorizeAttribute>();

            Assert.NotNull(roleAuthAttr);
        }

        [Theory]
        [InlineData("GetAll", AdminPermission.CouponsRead)]
        [InlineData("GetById", AdminPermission.CouponsRead)]
        [InlineData("Add", AdminPermission.CouponsAdd)]
        [InlineData("Update", AdminPermission.CouponsUpdate)]
        [InlineData("Delete", AdminPermission.CouponsDelete)]
        public void AdminCouponsController_Endpoints_HaveCorrectRequirePermissionAttribute(string methodName, AdminPermission expectedPermission)
        {
            var type = typeof(AdminCouponsController);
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
            var filter = new RequirePermissionAttribute(AdminPermission.CouponsRead);

            var user = new ClaimsPrincipal(new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.Role, nameof(UserType.Admin)) },
                "Bearer"
            ));

            var context = CreateFilterContext(user);

            filter.OnAuthorization(context);

            Assert.Null(context.Result); // Access granted
        }

        [Fact]
        public void RequirePermissionAttribute_Allows_SubAdmin_WithGrantedPermissionClaim()
        {
            var filter = new RequirePermissionAttribute(AdminPermission.CouponsRead);

            var user = new ClaimsPrincipal(new ClaimsIdentity(
                new[]
                {
                    new Claim(ClaimTypes.Role, nameof(UserType.SubAdmin)),
                    new Claim(PermissionCatalog.ClaimType, ((int)AdminPermission.CouponsRead).ToString())
                },
                "Bearer"
            ));

            var context = CreateFilterContext(user);

            filter.OnAuthorization(context);

            Assert.Null(context.Result); // Access granted
        }

        [Fact]
        public void RequirePermissionAttribute_Denies_SubAdmin_WithoutGrantedPermissionClaim()
        {
            var filter = new RequirePermissionAttribute(AdminPermission.CouponsDelete);

            // SubAdmin only has CouponsRead (2401), not CouponsDelete (2404)
            var user = new ClaimsPrincipal(new ClaimsIdentity(
                new[]
                {
                    new Claim(ClaimTypes.Role, nameof(UserType.SubAdmin)),
                    new Claim(PermissionCatalog.ClaimType, ((int)AdminPermission.CouponsRead).ToString())
                },
                "Bearer"
            ));

            var context = CreateFilterContext(user);

            filter.OnAuthorization(context);

            Assert.NotNull(context.Result);
            var objectResult = Assert.IsType<ObjectResult>(context.Result);
            Assert.Equal(StatusCodes.Status403Forbidden, objectResult.StatusCode);
        }

        [Fact]
        public void RequirePermissionAttribute_Denies_UnauthenticatedUser_With401()
        {
            var filter = new RequirePermissionAttribute(AdminPermission.CouponsRead);

            var user = new ClaimsPrincipal(new ClaimsIdentity()); // Not authenticated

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
