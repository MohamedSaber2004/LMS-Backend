using LMS.Application.Common.Security;
using LMS.Domain.Enums;
using Xunit;

namespace LMS.UnitTests
{
    public class AdminPermissionAndCatalogTests
    {
        [Fact]
        public void AdminPermission_CouponsEnums_HaveExpectedCodes()
        {
            Assert.Equal(2401, (int)AdminPermission.CouponsRead);
            Assert.Equal(2402, (int)AdminPermission.CouponsAdd);
            Assert.Equal(2403, (int)AdminPermission.CouponsUpdate);
            Assert.Equal(2404, (int)AdminPermission.CouponsDelete);
        }

        [Fact]
        public void PermissionCatalog_IsDefined_RecognizesCouponsPermissions()
        {
            Assert.True(PermissionCatalog.IsDefined(2401));
            Assert.True(PermissionCatalog.IsDefined(2402));
            Assert.True(PermissionCatalog.IsDefined(2403));
            Assert.True(PermissionCatalog.IsDefined(2404));
            Assert.False(PermissionCatalog.IsDefined(9999));
        }

        [Fact]
        public void PermissionCatalog_FeatureName_ExtractsCouponsFeature()
        {
            Assert.Equal("Coupons", PermissionCatalog.FeatureName(AdminPermission.CouponsRead));
            Assert.Equal("Coupons", PermissionCatalog.FeatureName(AdminPermission.CouponsAdd));
            Assert.Equal("Coupons", PermissionCatalog.FeatureName(AdminPermission.CouponsUpdate));
            Assert.Equal("Coupons", PermissionCatalog.FeatureName(AdminPermission.CouponsDelete));
        }

        [Fact]
        public void PermissionCatalog_ActionName_ExtractsActions()
        {
            Assert.Equal(PermissionCatalog.ReadAction, PermissionCatalog.ActionName(AdminPermission.CouponsRead));
            Assert.Equal(PermissionCatalog.AddAction, PermissionCatalog.ActionName(AdminPermission.CouponsAdd));
            Assert.Equal(PermissionCatalog.UpdateAction, PermissionCatalog.ActionName(AdminPermission.CouponsUpdate));
            Assert.Equal(PermissionCatalog.DeleteAction, PermissionCatalog.ActionName(AdminPermission.CouponsDelete));
        }

        [Fact]
        public void PermissionCatalog_Features_ContainsCoupons()
        {
            Assert.Contains("Coupons", PermissionCatalog.Features);
        }

        [Fact]
        public void PermissionCatalog_ForFeature_ReturnsAllFourCouponsPermissions()
        {
            var couponPermissions = PermissionCatalog.ForFeature("Coupons").ToList();

            Assert.Equal(4, couponPermissions.Count);
            Assert.Contains(AdminPermission.CouponsRead, couponPermissions);
            Assert.Contains(AdminPermission.CouponsAdd, couponPermissions);
            Assert.Contains(AdminPermission.CouponsUpdate, couponPermissions);
            Assert.Contains(AdminPermission.CouponsDelete, couponPermissions);
        }

        [Fact]
        public void PermissionCatalog_DisplayNameKeys_MatchExpectedFormats()
        {
            Assert.Equal("Permissions.Features.Coupons", PermissionCatalog.FeatureDisplayNameKey(AdminPermission.CouponsRead));
            Assert.Equal("Permissions.Actions.Read", PermissionCatalog.ActionDisplayNameKey(AdminPermission.CouponsRead));
            Assert.Equal("Permissions.Actions.Add", PermissionCatalog.ActionDisplayNameKey(AdminPermission.CouponsAdd));
            Assert.Equal("Permissions.Actions.Update", PermissionCatalog.ActionDisplayNameKey(AdminPermission.CouponsUpdate));
            Assert.Equal("Permissions.Actions.Delete", PermissionCatalog.ActionDisplayNameKey(AdminPermission.CouponsDelete));
        }

        [Fact]
        public void AdminPermission_NotificationsEnums_HaveExpectedCodes()
        {
            Assert.Equal(2501, (int)AdminPermission.NotificationsRead);
            Assert.Equal(2502, (int)AdminPermission.NotificationsAdd);
        }

        [Fact]
        public void PermissionCatalog_IsDefined_RecognizesNotificationsPermissions()
        {
            Assert.True(PermissionCatalog.IsDefined(2501));
            Assert.True(PermissionCatalog.IsDefined(2502));
        }

        [Fact]
        public void PermissionCatalog_NotificationsFeature_MetadataMatchesExpected()
        {
            Assert.Equal("Notifications", PermissionCatalog.FeatureName(AdminPermission.NotificationsRead));
            Assert.Equal("Notifications", PermissionCatalog.FeatureName(AdminPermission.NotificationsAdd));
            Assert.Equal(PermissionCatalog.ReadAction, PermissionCatalog.ActionName(AdminPermission.NotificationsRead));
            Assert.Equal(PermissionCatalog.AddAction, PermissionCatalog.ActionName(AdminPermission.NotificationsAdd));
            Assert.Contains("Notifications", PermissionCatalog.Features);

            var notificationPermissions = PermissionCatalog.ForFeature("Notifications").ToList();
            Assert.Equal(2, notificationPermissions.Count);
            Assert.Contains(AdminPermission.NotificationsRead, notificationPermissions);
            Assert.Contains(AdminPermission.NotificationsAdd, notificationPermissions);
            Assert.Equal("Permissions.Features.Notifications", PermissionCatalog.FeatureDisplayNameKey(AdminPermission.NotificationsRead));
        }
    }
}
