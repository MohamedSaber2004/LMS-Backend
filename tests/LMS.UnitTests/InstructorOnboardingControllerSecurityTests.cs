using System.Reflection;
using LMS.API.Controllers.V1;
using LMS.API.Filters;
using Microsoft.AspNetCore.Authorization;
using Xunit;

namespace LMS.UnitTests
{
    public class InstructorOnboardingControllerSecurityTests
    {
        [Fact]
        public void InstructorOnboardingController_RequiresAuthenticationAndInstructorRole()
        {
            var type = typeof(InstructorOnboardingController);

            Assert.NotNull(type.GetCustomAttribute<AuthorizeAttribute>());
            Assert.NotNull(type.GetCustomAttribute<RoleAuthorizeAttribute>());
        }

        [Theory]
        [InlineData("GetQuestions")]
        [InlineData("SubmitAnswers")]
        [InlineData("GetMyAnswers")]
        [InlineData("GetStatus")]
        public void InstructorOnboardingController_Endpoints_DoNotRequireAdminPermission(string methodName)
        {
            var method = typeof(InstructorOnboardingController).GetMethod(methodName);

            Assert.NotNull(method);
            Assert.Null(method!.GetCustomAttribute<RequirePermissionAttribute>());
        }
    }
}
