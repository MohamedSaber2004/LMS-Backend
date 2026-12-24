using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using LMS.Application.Common.Interfaces;
using LMS.Application.Common.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace LMS.Infrastructure.Services.Notifications
{
    public sealed class FcmPushService : IFcmPushService
    {
        private const int MulticastBatchSize = 500;
        private static readonly object InitLock = new();

        private readonly ILmsDbContext _context;
        private readonly FirebaseSettings _settings;
        private readonly IHostEnvironment _environment;
        private readonly ILogger<FcmPushService> _logger;

        public FcmPushService(
            ILmsDbContext context,
            IOptions<FirebaseSettings> options,
            IHostEnvironment environment,
            ILogger<FcmPushService> logger)
        {
            _context = context;
            _settings = options?.Value ?? new FirebaseSettings();
            _environment = environment;
            _logger = logger;
        }

        public async Task SendToUsersAsync(
            IReadOnlyCollection<Guid> userIds,
            string title,
            string body,
            IReadOnlyDictionary<string, string>? data = null,
            CancellationToken cancellationToken = default)
        {
            if (!_settings.Enabled || userIds.Count == 0)
            {
                _logger.LogInformation(
                    "FCM send skipped (Enabled={Enabled}, UserCount={UserCount})",
                    _settings.Enabled,
                    userIds.Count);
                return;
            }

            var messaging = GetOrInitializeMessaging();
            if (messaging is null)
            {
                return;
            }

            var tokens = await _context.UserFcmTokens
                .AsNoTracking()
                .Where(t => userIds.Contains(t.UserId))
                .Select(t => t.Token)
                .Distinct()
                .ToListAsync(cancellationToken);

            if (tokens.Count == 0)
            {
                _logger.LogWarning(
                    "FCM send skipped: no active tokens found for {UserCount} user(s)",
                    userIds.Count);
                return;
            }

            var invalidTokens = new List<string>();

            foreach (var batch in tokens.Chunk(MulticastBatchSize))
            {
                var message = new MulticastMessage
                {
                    Tokens = batch,
                    Notification = new Notification
                    {
                        Title = title,
                        Body = body
                    },
                    Data = data is null ? null : new Dictionary<string, string>(data),
                    Webpush = BuildWebpushConfig(title, body),
                    Android = BuildAndroidConfig(),
                    Apns = BuildApnsConfig()
                };

                var response = await messaging.SendEachForMulticastAsync(message, cancellationToken);
                _logger.LogInformation(
                    "FCM batch sent: Success={SuccessCount}, Failure={FailureCount}, BatchSize={BatchSize}",
                    response.SuccessCount,
                    response.FailureCount,
                    batch.Length);

                if (response.FailureCount <= 0)
                {
                    continue;
                }

                for (var i = 0; i < response.Responses.Count; i++)
                {
                    var item = response.Responses[i];
                    if (item.IsSuccess)
                    {
                        continue;
                    }

                    var code = item.Exception?.MessagingErrorCode;
                    if (code is MessagingErrorCode.Unregistered or MessagingErrorCode.InvalidArgument)
                    {
                        invalidTokens.Add(batch[i]);
                    }
                    else
                    {
                        _logger.LogWarning(
                            item.Exception,
                            "FCM send failed for token index {Index} with code {ErrorCode}",
                            i,
                            code);
                    }
                }
            }

            if (invalidTokens.Count > 0)
            {
                await DeactivateInvalidTokensAsync(invalidTokens, cancellationToken);
            }
        }

        private FirebaseMessaging? GetOrInitializeMessaging()
        {
            try
            {
                if (FirebaseApp.DefaultInstance is null)
                {
                    lock (InitLock)
                    {
                        if (FirebaseApp.DefaultInstance is null)
                        {
                            var credential = ResolveCredential();
                            if (credential is null)
                            {
                                _logger.LogWarning(
                                    "Firebase is enabled but no service account JSON was found in the 'Firebase' folder.");
                                return null;
                            }

                            var appOptions = new AppOptions
                            {
                                Credential = credential
                            };

                            FirebaseApp.Create(appOptions);
                        }
                    }
                }

                return FirebaseMessaging.DefaultInstance;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to initialize FirebaseApp.");
                return null;
            }
        }

        private GoogleCredential? ResolveCredential()
        {
            var jsonPath = FindFirebaseJsonFile(_environment.ContentRootPath)
                ?? FindFirebaseJsonFile(AppContext.BaseDirectory);

            if (jsonPath is not null)
            {
                _logger.LogInformation("Firebase credential loaded from: {JsonPath}", jsonPath);
                return CredentialFactory.FromFile<ServiceAccountCredential>(jsonPath)
                    .ToGoogleCredential();
            }

            return GoogleCredential.GetApplicationDefault();
        }

        private static string? FindFirebaseJsonFile(string rootDirectory)
        {
            if (string.IsNullOrWhiteSpace(rootDirectory))
            {
                return null;
            }

            var firebaseFolder = Path.Combine(rootDirectory, "Firebase");
            if (!Directory.Exists(firebaseFolder))
            {
                return null;
            }

            return Directory.EnumerateFiles(firebaseFolder, "*.json", SearchOption.TopDirectoryOnly)
                .FirstOrDefault();
        }

        private async Task DeactivateInvalidTokensAsync(
            IReadOnlyCollection<string> invalidTokens,
            CancellationToken cancellationToken)
        {
            try
            {
                var now = DateTime.UtcNow;
                await _context.UserFcmTokens
                    .Where(t => invalidTokens.Contains(t.Token))
                    .ExecuteUpdateAsync(
                        setters => setters
                            .SetProperty(t => t.IsDeleted, true)
                            .SetProperty(t => t.IsActive, false)
                            .SetProperty(t => t.DeletedAt, (DateTime?)now)
                            .SetProperty(t => t.DeletedBy, "FCM"),
                        cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogWarning(ex, "Failed to deactivate {Count} invalid FCM tokens.", invalidTokens.Count);
            }
        }

        private WebpushConfig BuildWebpushConfig(string title, string body)
        {
            var web = _settings.Web;
            var config = new WebpushConfig
            {
                Notification = new WebpushNotification
                {
                    Title = title,
                    Body = body,
                    Icon = string.IsNullOrWhiteSpace(web.Icon) ? null : web.Icon,
                    Badge = string.IsNullOrWhiteSpace(web.Badge) ? null : web.Badge
                }
            };

            if (!string.IsNullOrWhiteSpace(web.Urgency))
            {
                config.Headers = new Dictionary<string, string>
                {
                    ["Urgency"] = web.Urgency
                };
            }

            if (!string.IsNullOrWhiteSpace(web.Link))
            {
                config.FcmOptions = new WebpushFcmOptions
                {
                    Link = web.Link
                };
            }

            return config;
        }

        private AndroidConfig BuildAndroidConfig()
        {
            var android = _settings.Android;
            var priority = string.Equals(android.Priority, "normal", StringComparison.OrdinalIgnoreCase)
                ? Priority.Normal
                : Priority.High;

            return new AndroidConfig
            {
                Priority = priority,
                TimeToLive = android.TimeToLiveSeconds is > 0
                    ? TimeSpan.FromSeconds(android.TimeToLiveSeconds.Value)
                    : null,
                Notification = new AndroidNotification
                {
                    ChannelId = string.IsNullOrWhiteSpace(android.ChannelId) ? null : android.ChannelId,
                    Icon = string.IsNullOrWhiteSpace(android.Icon) ? null : android.Icon,
                    Sound = string.IsNullOrWhiteSpace(android.Sound) ? null : android.Sound,
                    Priority = NotificationPriority.HIGH,
                    DefaultSound = true,
                    DefaultVibrateTimings = true
                }
            };
        }

        private ApnsConfig BuildApnsConfig()
        {
            var ios = _settings.Ios;
            return new ApnsConfig
            {
                Headers = new Dictionary<string, string>
                {
                    ["apns-priority"] = "10",
                    ["apns-push-type"] = "alert"
                },
                Aps = new Aps
                {
                    Sound = string.IsNullOrWhiteSpace(ios.Sound) ? null : ios.Sound,
                    Badge = ios.Badge,
                    MutableContent = ios.MutableContent
                }
            };
        }
    }
}
