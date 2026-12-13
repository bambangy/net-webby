using Webby.Core.Shared.Enums;

namespace Webby.Core.Shared
{
    /// <summary>
    /// Pure, zero-dependency User-Agent heuristics — kept out of Core.Web so it can be unit tested
    /// without ASP.NET Core and reused anywhere a raw User-Agent string shows up (logs, webhooks),
    /// not just the current HTTP request. This is coarse string-matching, not a full UA-parsing
    /// library: good enough for routing/UI decisions, not for analytics-grade device detection.
    /// Swap <see cref="Contract.Platform.IClientPlatformAccessor"/>'s registration for a smarter
    /// implementation (e.g. wrapping a dedicated UA-parsing package) if that's ever needed.
    /// </summary>
    public static class ClientPlatformParser
    {
        public static ClientPlatformInfo Parse(string? userAgent)
        {
            var ua = userAgent ?? string.Empty;

            if (ua.Length == 0)
            {
                return ClientPlatformInfo.Unknown;
            }

            var operatingSystem = DetectOperatingSystem(ua);

            return new ClientPlatformInfo
            {
                DeviceType = DetectDeviceType(ua, operatingSystem),
                OperatingSystem = operatingSystem,
                UserAgent = ua,
            };
        }

        private static ClientOperatingSystem DetectOperatingSystem(string ua)
        {
            if (Contains(ua, "Android")) return ClientOperatingSystem.Android;
            if (Contains(ua, "iPhone") || Contains(ua, "iPad") || Contains(ua, "iPod")) return ClientOperatingSystem.Ios;
            if (Contains(ua, "Windows")) return ClientOperatingSystem.Windows;
            if (Contains(ua, "Mac OS X") || Contains(ua, "Macintosh")) return ClientOperatingSystem.MacOs;
            if (Contains(ua, "Linux")) return ClientOperatingSystem.Linux;

            return ClientOperatingSystem.Unknown;
        }

        private static DeviceType DetectDeviceType(string ua, ClientOperatingSystem operatingSystem)
        {
            // iPadOS/recent Android tablets drop "Mobile" from their UA — treat Android without it as tablet.
            var isTablet = Contains(ua, "iPad")
                || Contains(ua, "Tablet")
                || (operatingSystem == ClientOperatingSystem.Android && !Contains(ua, "Mobile"));

            if (isTablet) return DeviceType.Tablet;

            var isMobile = Contains(ua, "Mobi")
                || Contains(ua, "Windows Phone")
                || Contains(ua, "BlackBerry")
                || operatingSystem is ClientOperatingSystem.Android or ClientOperatingSystem.Ios;

            return isMobile ? DeviceType.Mobile : DeviceType.Desktop;
        }

        private static bool Contains(string haystack, string needle)
            => haystack.Contains(needle, StringComparison.OrdinalIgnoreCase);
    }
}
