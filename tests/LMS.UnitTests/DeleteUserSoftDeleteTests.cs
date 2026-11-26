using System.Reflection;
using LMS.API.Controllers.V1;
using LMS.API.Filters;
using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Models;
using LMS.Application.Features.Authentication.Commands.DeleteAccount;
using LMS.Application.Features.Users.Commands.DeleteUser;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using Moq;
using Xunit;

namespace LMS.UnitTests
{
    public class DeleteUserSoftDeleteTests
    {
        [Fact]
        public void UsersController_Delete_HasCorrectSecurityAttributes()
        {
            var type = typeof(UsersController);
            var deleteMethod = type.GetMethod("Delete");

            Assert.NotNull(deleteMethod);

            var requirePermAttr = deleteMethod.GetCustomAttribute<RequirePermissionAttribute>();
            Assert.NotNull(requirePermAttr);

            var field = typeof(RequirePermissionAttribute).GetField("_permission", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.NotNull(field);
            var permission = (AdminPermission)field.GetValue(requirePermAttr)!;
            Assert.Equal(AdminPermission.UsersDelete, permission);
        }

        [Fact]
        public void ApplicationUser_MarkAsDeleted_SetsSoftDeleteFlags()
        {
            var user = new ApplicationUser();
            user.SetFullName("Test User");
            Assert.False(user.IsDeleted);
            Assert.True(user.IsActive);
            Assert.Null(user.DeletedAt);

            user.MarkAsDeleted();

            Assert.True(user.IsDeleted);
            Assert.False(user.IsActive);
            Assert.NotNull(user.DeletedAt);
            Assert.NotNull(user.UpdatedAt);
        }

        [Fact]
        public async Task DeleteUserCommandHandler_CallsSoftDeleteUserAsync()
        {
            var userId = Guid.NewGuid();
            var user = new ApplicationUser
            {
                Id = userId,
                UserName = "test@example.com",
                Email = "test@example.com"
            };
            user.SetFullName("Test User");

            var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
            var userManagerMock = new Mock<UserManager<ApplicationUser>>(
                userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString()))
                .ReturnsAsync(user);

            var mockDeletionService = new Mock<IUserAccountDeletionService>();
            var mockLocalizer = new Mock<IStringLocalizer<Messages>>();
            mockLocalizer.Setup(l => l[LocalizationKeys.Users.UserDeletedSuccess])
                .Returns(new LocalizedString(LocalizationKeys.Users.UserDeletedSuccess, "User deleted successfully"));

            var handler = new DeleteUserCommandHandler(userManagerMock.Object, mockDeletionService.Object, mockLocalizer.Object);

            var result = await handler.Handle(new DeleteUserCommand { Id = userId }, CancellationToken.None);

            Assert.NotNull(result);
            Assert.True(result.Succeeded);
            mockDeletionService.Verify(s => s.SoftDeleteUserAsync(userId, It.IsAny<CancellationToken>()), Times.Once);
            mockDeletionService.Verify(s => s.HardDeleteUserAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task DeleteUserCommandHandler_WhenUserNotFound_ThrowsNotFoundException()
        {
            var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
            var userManagerMock = new Mock<UserManager<ApplicationUser>>(
                userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            userManagerMock.Setup(m => m.FindByIdAsync(It.IsAny<string>()))
                .ReturnsAsync((ApplicationUser?)null);

            var mockDeletionService = new Mock<IUserAccountDeletionService>();
            var mockLocalizer = new Mock<IStringLocalizer<Messages>>();

            var handler = new DeleteUserCommandHandler(userManagerMock.Object, mockDeletionService.Object, mockLocalizer.Object);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                handler.Handle(new DeleteUserCommand { Id = Guid.NewGuid() }, CancellationToken.None));
        }

        [Fact]
        public async Task DeleteUserCommandHandler_WhenUserAlreadyDeleted_ThrowsNotFoundException()
        {
            var userId = Guid.NewGuid();
            var user = new ApplicationUser
            {
                Id = userId,
                UserName = "deleted@example.com",
                Email = "deleted@example.com"
            };
            user.SetFullName("Deleted User");
            user.MarkAsDeleted();

            var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
            var userManagerMock = new Mock<UserManager<ApplicationUser>>(
                userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString()))
                .ReturnsAsync(user);

            var mockDeletionService = new Mock<IUserAccountDeletionService>();
            var mockLocalizer = new Mock<IStringLocalizer<Messages>>();

            var handler = new DeleteUserCommandHandler(userManagerMock.Object, mockDeletionService.Object, mockLocalizer.Object);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                handler.Handle(new DeleteUserCommand { Id = userId }, CancellationToken.None));
        }

        [Fact]
        public async Task DeleteAccountCommandHandler_CallsSoftDeleteUserAsync()
        {
            var userId = Guid.NewGuid();
            var user = new ApplicationUser
            {
                Id = userId,
                UserName = "account@example.com",
                Email = "account@example.com"
            };
            user.SetFullName("Account User");

            var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
            var userManagerMock = new Mock<UserManager<ApplicationUser>>(
                userStoreMock.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            userManagerMock.Setup(m => m.FindByIdAsync(userId.ToString()))
                .ReturnsAsync(user);

            var mockCurrentUser = new Mock<LMS.API.Services.ICurrentUserService>();
            mockCurrentUser.Setup(m => m.UserId).Returns(userId);

            var mockDeletionService = new Mock<IUserAccountDeletionService>();
            var mockLocalizer = new Mock<IStringLocalizer<Messages>>();
            mockLocalizer.Setup(l => l[LocalizationKeys.Authentication.AccountDeletedSuccess])
                .Returns(new LocalizedString(LocalizationKeys.Authentication.AccountDeletedSuccess, "Account deleted successfully"));

            var handler = new DeleteAccountCommandHandler(
                userManagerMock.Object,
                mockCurrentUser.Object,
                mockDeletionService.Object,
                mockLocalizer.Object);

            var result = await handler.Handle(new DeleteAccountCommand(), CancellationToken.None);

            Assert.NotNull(result);
            Assert.True(result.Succeeded);
            mockDeletionService.Verify(s => s.SoftDeleteUserAsync(userId, It.IsAny<CancellationToken>()), Times.Once);
            mockDeletionService.Verify(s => s.HardDeleteUserAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
