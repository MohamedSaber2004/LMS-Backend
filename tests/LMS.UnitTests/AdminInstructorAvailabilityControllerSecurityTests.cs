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
    public class AdminInstructorAvailabilityControllerSecurityTests
    {
        [Fact]
        public void InstructorAvailabilityAdminController_HasRoleAuthorizeAttribute()
        {
            var type = typeof(InstructorAvailabilityAdminController);
            var roleAuthAttr = type.GetCustomAttribute<RoleAuthorizeAttribute>();

            Assert.NotNull(roleAuthAttr);
        }

        [Theory]
        [InlineData("GetAllPagginated", AdminPermission.InstructorAvailabilityRead)]
        [InlineData("GetInstructorAvailability", AdminPermission.InstructorAvailabilityRead)]
        [InlineData("GetInstructorCalendar", AdminPermission.InstructorAvailabilityRead)]
        [InlineData("AddSlot", AdminPermission.InstructorAvailabilityAdd)]
        [InlineData("EditSlot", AdminPermission.InstructorAvailabilityUpdate)]
        [InlineData("EditSlotForInstructor", AdminPermission.InstructorAvailabilityUpdate)]
        [InlineData("DeleteSlot", AdminPermission.InstructorAvailabilityDelete)]
        [InlineData("DeleteSlotForInstructor", AdminPermission.InstructorAvailabilityDelete)]
        [InlineData("SetDay", AdminPermission.InstructorAvailabilityUpdate)]
        [InlineData("SetWindowForInstructor", AdminPermission.InstructorAvailabilityUpdate)]
        [InlineData("SetWindow", AdminPermission.InstructorAvailabilityUpdate)]
        [InlineData("SetVacationMode", AdminPermission.InstructorAvailabilityUpdate)]
        public void InstructorAvailabilityAdminController_Endpoints_HaveCorrectRequirePermissionAttribute(string methodName, AdminPermission expectedPermission)
        {
            var type = typeof(InstructorAvailabilityAdminController);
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
        public void RequirePermissionAttribute_Allows_SuperAdmin_For_InstructorAvailabilityRead()
        {
            var filter = new RequirePermissionAttribute(AdminPermission.InstructorAvailabilityRead);

            var user = new ClaimsPrincipal(new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.Role, nameof(UserType.Admin)) },
                "Bearer"
            ));

            var context = CreateFilterContext(user);

            filter.OnAuthorization(context);

            Assert.Null(context.Result);
        }

        [Fact]
        public void RequirePermissionAttribute_Allows_SubAdmin_With_InstructorAvailabilityUpdate()
        {
            var filter = new RequirePermissionAttribute(AdminPermission.InstructorAvailabilityUpdate);

            var user = new ClaimsPrincipal(new ClaimsIdentity(
                new[]
                {
                    new Claim(ClaimTypes.Role, nameof(UserType.SubAdmin)),
                    new Claim(PermissionCatalog.ClaimType, ((int)AdminPermission.InstructorAvailabilityUpdate).ToString())
                },
                "Bearer"
            ));

            var context = CreateFilterContext(user);

            filter.OnAuthorization(context);

            Assert.Null(context.Result);
        }

        [Fact]
        public void RequirePermissionAttribute_Denies_SubAdmin_Without_InstructorAvailabilityUpdate()
        {
            var filter = new RequirePermissionAttribute(AdminPermission.InstructorAvailabilityUpdate);

            // SubAdmin only has Read (1201), not Update (1203)
            var user = new ClaimsPrincipal(new ClaimsIdentity(
                new[]
                {
                    new Claim(ClaimTypes.Role, nameof(UserType.SubAdmin)),
                    new Claim(PermissionCatalog.ClaimType, ((int)AdminPermission.InstructorAvailabilityRead).ToString())
                },
                "Bearer"
            ));

            var context = CreateFilterContext(user);

            filter.OnAuthorization(context);

            Assert.NotNull(context.Result);
            var objectResult = Assert.IsType<ObjectResult>(context.Result);
            Assert.Equal(StatusCodes.Status403Forbidden, objectResult.StatusCode);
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
