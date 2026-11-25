using LMS.Application.Common.Exceptions;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Services;
using LMS.Application.Localization;
using LMS.Domain.Entities;
using LMS.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LMS.Application.Features.Authentication
{
    internal static class DeviceLimitPolicy
    {
        public static async Task EnsureDeviceSlotAvailableAsync(
            ILmsDbContext context,
            Guid userId,
            string? deviceKey,
            DateTime nowUtc,
            CancellationToken cancellationToken,
            string? deviceName = null,
            string? deviceType = null,
            bool isMobile = false)
        {
            var learnerId = await context.Learners
                .AsNoTracking()
                .Where(learner => learner.UserId == userId)
                .Select(learner => (Guid?)learner.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (learnerId is null)
            {
                return;
            }

            var hasActiveSubscription = await context.LearnerSubscriptions
                .AsNoTracking()
                .AnyAsync(subscription => subscription.LearnerId == learnerId.Value
                    && subscription.Status == SubscriptionStatus.Active
                    && subscription.StartsAtUtc <= nowUtc
                    && subscription.EndsAtUtc > nowUtc,
                    cancellationToken);

            if (!hasActiveSubscription)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(deviceKey))
            {
                return;
            }

            var policy = await LearnerDevicePolicyResolver.ResolveAsync(context, cancellationToken);
            var cutoff = nowUtc.AddDays(-policy.InactivityDays);

            var activeCount = await context.LearnerDevices
                .CountAsync(device => device.LearnerId == learnerId.Value
                    && device.LastSeenAt >= cutoff,
                    cancellationToken);

            var registeredDevice = await context.LearnerDevices
                .FirstOrDefaultAsync(device => device.LearnerId == learnerId.Value
                    && device.DeviceKey == deviceKey,
                    cancellationToken);

            if (registeredDevice is not null && registeredDevice.LastSeenAt >= cutoff)
            {
                registeredDevice.MarkSeen(nowUtc, deviceName, deviceType, isMobile);
                return;
            }

            if (activeCount >= SubscriptionPlan.DeviceLimit)
            {
                throw new ForbiddenException(
                    LocalizationKeys.Authentication.DeviceLimitReached, SubscriptionPlan.DeviceLimit);
            }

            if (registeredDevice is not null)
            {
                registeredDevice.MarkSeen(nowUtc, deviceName, deviceType, isMobile);
                return;
            }

            await context.LearnerDevices.AddAsync(
                LearnerDevice.Create(learnerId.Value, deviceKey, nowUtc, deviceName, deviceType, isMobile),
                cancellationToken);
        }

        public static async Task EnsureRefreshDeviceAllowedAsync(
            ILmsDbContext context,
            Guid userId,
            string? deviceKey,
            DateTime nowUtc,
            CancellationToken cancellationToken,
            string? deviceName = null,
            string? deviceType = null,
            bool isMobile = false)
        {
            var learnerId = await context.Learners
                .AsNoTracking()
                .Where(learner => learner.UserId == userId)
                .Select(learner => (Guid?)learner.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (learnerId is null)
            {
                return;
            }

            var hasActiveSubscription = await context.LearnerSubscriptions
                .AsNoTracking()
                .AnyAsync(subscription => subscription.LearnerId == learnerId.Value
                    && subscription.Status == SubscriptionStatus.Active
                    && subscription.StartsAtUtc <= nowUtc
                    && subscription.EndsAtUtc > nowUtc,
                    cancellationToken);

            if (!hasActiveSubscription)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(deviceKey))
            {
                return;
            }

            var registeredDevice = await context.LearnerDevices
                .FirstOrDefaultAsync(device => device.LearnerId == learnerId.Value
                    && device.DeviceKey == deviceKey,
                    cancellationToken);

            if (registeredDevice is null)
            {
                throw new ForbiddenException(LocalizationKeys.Authentication.DeviceNotRegistered);
            }

            var policy = await LearnerDevicePolicyResolver.ResolveAsync(context, cancellationToken);
            var cutoff = nowUtc.AddDays(-policy.InactivityDays);

            if (registeredDevice.LastSeenAt < cutoff)
            {
                var activeCount = await context.LearnerDevices
                    .CountAsync(device => device.LearnerId == learnerId.Value
                        && device.LastSeenAt >= cutoff,
                        cancellationToken);

                if (activeCount >= SubscriptionPlan.DeviceLimit)
                {
                    throw new ForbiddenException(
                        LocalizationKeys.Authentication.DeviceLimitReached, SubscriptionPlan.DeviceLimit);
                }
            }

            registeredDevice.MarkSeen(nowUtc, deviceName, deviceType, isMobile);
        }
    }
}
