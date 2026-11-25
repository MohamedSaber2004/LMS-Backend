using System.Text.RegularExpressions;

namespace LMS.Application.Common.Helpers
{
    public static class UserAgentParser
    {
        public sealed record DeviceInfo(string DeviceName, string DeviceType, bool IsMobile);

        public static DeviceInfo Parse(string? userAgent)
        {
            if (string.IsNullOrWhiteSpace(userAgent))
            {
                return new DeviceInfo("Unknown Device", "Web", false);
            }

            var isMobile = userAgent.Contains("Mobile", StringComparison.OrdinalIgnoreCase)
                           || userAgent.Contains("Android", StringComparison.OrdinalIgnoreCase)
                           || userAgent.Contains("iPhone", StringComparison.OrdinalIgnoreCase)
                           || userAgent.Contains("iPad", StringComparison.OrdinalIgnoreCase)
                           || userAgent.Contains("iPod", StringComparison.OrdinalIgnoreCase);

            var deviceType = isMobile ? "Mobile" : "Web";
            var deviceName = ExtractDeviceName(userAgent, isMobile);

            return new DeviceInfo(deviceName, deviceType, isMobile);
        }

        private static string ExtractDeviceName(string userAgent, bool isMobile)
        {
            // 1. Android devices: look for Android version and model inside parenthesis
            // Example: Mozilla/5.0 (Linux; Android 14; SM-S928B Build/...)
            if (userAgent.Contains("Android", StringComparison.OrdinalIgnoreCase))
            {
                var match = Regex.Match(userAgent, @"Android\s*([0-9\.]+)?;\s*([^;\)\/]+)", RegexOptions.IgnoreCase);
                if (match.Success)
                {
                    var version = match.Groups[1].Value.Trim();
                    var model = match.Groups[2].Value.Trim();

                    // Filter out generic words like 'K' or 'Build'
                    if (!string.IsNullOrWhiteSpace(model) && !model.Equals("K", StringComparison.OrdinalIgnoreCase))
                    {
                        var verSuffix = !string.IsNullOrEmpty(version) ? $" (Android {version})" : " (Android)";
                        return $"{model}{verSuffix}";
                    }

                    if (!string.IsNullOrEmpty(version))
                    {
                        return $"Android Device (v{version})";
                    }
                }

                return "Android Device";
            }

            // 2. iOS devices: iPhone, iPad, iPod
            if (userAgent.Contains("iPhone", StringComparison.OrdinalIgnoreCase))
            {
                var iosVerMatch = Regex.Match(userAgent, @"iPhone OS\s*([0-9_]+)", RegexOptions.IgnoreCase);
                var iosVer = iosVerMatch.Success ? iosVerMatch.Groups[1].Value.Replace('_', '.') : null;
                return !string.IsNullOrEmpty(iosVer) ? $"Apple iPhone (iOS {iosVer})" : "Apple iPhone";
            }

            if (userAgent.Contains("iPad", StringComparison.OrdinalIgnoreCase))
            {
                var ipadVerMatch = Regex.Match(userAgent, @"CPU OS\s*([0-9_]+)", RegexOptions.IgnoreCase);
                var ipadVer = ipadVerMatch.Success ? ipadVerMatch.Groups[1].Value.Replace('_', '.') : null;
                return !string.IsNullOrEmpty(ipadVer) ? $"Apple iPad (iPadOS {ipadVer})" : "Apple iPad";
            }

            // 3. Desktop / Web browsers: Browser on Operating System
            var browser = "Browser";
            if (userAgent.Contains("Edg/", StringComparison.OrdinalIgnoreCase))
                browser = "Microsoft Edge";
            else if (userAgent.Contains("Chrome", StringComparison.OrdinalIgnoreCase) && !userAgent.Contains("Edg", StringComparison.OrdinalIgnoreCase))
                browser = "Google Chrome";
            else if (userAgent.Contains("Safari", StringComparison.OrdinalIgnoreCase) && !userAgent.Contains("Chrome", StringComparison.OrdinalIgnoreCase))
                browser = "Apple Safari";
            else if (userAgent.Contains("Firefox", StringComparison.OrdinalIgnoreCase))
                browser = "Mozilla Firefox";
            else if (userAgent.Contains("OPR/", StringComparison.OrdinalIgnoreCase) || userAgent.Contains("Opera", StringComparison.OrdinalIgnoreCase))
                browser = "Opera";

            var os = string.Empty;
            if (userAgent.Contains("Windows NT 10.0", StringComparison.OrdinalIgnoreCase))
                os = "Windows 11/10";
            else if (userAgent.Contains("Windows NT 6.3", StringComparison.OrdinalIgnoreCase))
                os = "Windows 8.1";
            else if (userAgent.Contains("Windows NT 6.1", StringComparison.OrdinalIgnoreCase))
                os = "Windows 7";
            else if (userAgent.Contains("Windows", StringComparison.OrdinalIgnoreCase))
                os = "Windows";
            else if (userAgent.Contains("Macintosh", StringComparison.OrdinalIgnoreCase) || userAgent.Contains("Mac OS", StringComparison.OrdinalIgnoreCase))
                os = "macOS";
            else if (userAgent.Contains("Linux", StringComparison.OrdinalIgnoreCase))
                os = "Linux";

            if (!string.IsNullOrEmpty(os))
            {
                return $"{browser} on {os}";
            }

            return browser;
        }
    }
}
