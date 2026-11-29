using System.Reflection;
using LMS.API.Controllers.V1;
using LMS.API.Filters;
using Microsoft.AspNetCore.Authorization;
using Xunit;

namespace LMS.UnitTests
{
    public class TeacherStudentsControllerSecurityTests
    {
        [Fact]
        public void TeacherStudentsController_RequiresAuthenticationAndInstructorRole()
        {
            var type = typeof(TeacherStudentsController);

            Assert.NotNull(type.GetCustomAttribute<AuthorizeAttribute>());
            Assert.NotNull(type.GetCustomAttribute<RoleAuthorizeAttribute>());
        }

        [Theory]
        [InlineData("GetMyStudents")]
        [InlineData("GetLearnerOnboardingAnswers")]
        public void TeacherStudentsController_Endpoints_DoNotRequireAdminPermission(string methodName)
        {
            var method = typeof(TeacherStudentsController).GetMethod(methodName);

            Assert.NotNull(method);
            Assert.Null(method!.GetCustomAttribute<RequirePermissionAttribute>());
        }
    }
}
