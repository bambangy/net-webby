using Webby.Core.Shared.Enums;

namespace Webby.Core.Shared
{
    /// <summary>
    /// Coarse client classification for a single request, used for platform-based routing/UI
    /// decisions (not persisted, so these are plain enums rather than a <see cref="SmartEnum{T}"/>
    /// — rule #7 in AGENTS.md is about entity columns, which this is not).
    /// </summary>
    public sealed class ClientPlatformInfo
    {
        public required DeviceType DeviceType { get; init; }
        public required ClientOperatingSystem OperatingSystem { get; init; }
        public required string UserAgent { get; init; }

        public bool IsDesktop => DeviceType == DeviceType.Desktop;
        public bool IsMobile => DeviceType == DeviceType.Mobile;
        public bool IsTablet => DeviceType == DeviceType.Tablet;
        public bool IsAndroid => OperatingSystem == ClientOperatingSystem.Android;
        public bool IsIos => OperatingSystem == ClientOperatingSystem.Ios;
        public bool IsWindows => OperatingSystem == ClientOperatingSystem.Windows;
        public bool IsMacOs => OperatingSystem == ClientOperatingSystem.MacOs;
        public bool IsLinux => OperatingSystem == ClientOperatingSystem.Linux;

        public static ClientPlatformInfo Unknown { get; } = new()
        {
            DeviceType = DeviceType.Unknown,
            OperatingSystem = ClientOperatingSystem.Unknown,
            UserAgent = string.Empty,
        };
    }
}
