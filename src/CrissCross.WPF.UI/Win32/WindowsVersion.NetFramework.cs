// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if NETFRAMEWORK
using System;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Win32;
#else
namespace CrissCross.WPF.UI.Win32;
#endif

/// <summary>Reads the version of Windows.</summary>
[ExcludeFromCodeCoverage]
internal static class WindowsVersion
{
    /// <summary>The Windows registry path that stores the current OS version.</summary>
    private const string CurrentVersionRegistryPath = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion";

    /// <summary>Gets the version of Windows from the registry, as the runtime can report an older one.</summary>
    /// <returns>The operating system version from the registry.</returns>
    internal static Version Read()
    {
        var major = GetRegistryVersionPart("CurrentMajorVersionNumber", 0);
        var minor = GetRegistryVersionPart("CurrentMinorVersionNumber", 1);
        var build = GetRegistryStringValueAsInt("CurrentBuildNumber");

        return new(major, minor, build);
    }

    /// <summary>Gets a registry version part with a fallback to the legacy CurrentVersion string.</summary>
    /// <param name="valueName">The name of the registry value.</param>
    /// <param name="fallbackIndex">The legacy CurrentVersion segment index.</param>
    /// <returns>The parsed version part, or 0.</returns>
    private static int GetRegistryVersionPart(string valueName, int fallbackIndex) =>
        TryGetRegistryValue(CurrentVersionRegistryPath, valueName, out var value) && value is int versionPart
            ? versionPart
            : GetCurrentVersionPart(fallbackIndex);

    /// <summary>Gets a legacy CurrentVersion string segment as an integer.</summary>
    /// <param name="index">The segment index.</param>
    /// <returns>The parsed version segment, or 0.</returns>
    private static int GetCurrentVersionPart(int index)
    {
        if (
            !TryGetRegistryValue(CurrentVersionRegistryPath, "CurrentVersion", out var value)
            || value is not string version)
        {
            return 0;
        }

        var versionParts = version.Split('.');
        return versionParts.Length > index && int.TryParse(versionParts[index], out var versionPart) ? versionPart : 0;
    }

    /// <summary>Gets a registry string value as an integer.</summary>
    /// <param name="valueName">The name of the registry value.</param>
    /// <returns>The parsed integer value, or 0.</returns>
    private static int GetRegistryStringValueAsInt(string valueName)
    {
        if (!TryGetRegistryValue(CurrentVersionRegistryPath, valueName, out var value) || value is not string text)
        {
            return 0;
        }

        return int.TryParse(text, out var result) ? result : 0;
    }

    /// <summary>Tries to read a registry value.</summary>
    /// <param name="path">The registry path.</param>
    /// <param name="valueName">The name of the registry value.</param>
    /// <param name="value">Receives the registry entry's value on success, or null otherwise.</param>
    /// <returns><c>true</c> if the registry value was found; otherwise, <c>false</c>.</returns>
    private static bool TryGetRegistryValue(string path, string valueName, out object? value)
    {
        value = null;

        try
        {
            using var rk = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(path);

            if (rk is null)
            {
                return false;
            }

            value = rk.GetValue(valueName);

            return value is not null;
        }
        catch
        {
            return false;
        }
    }
}
#endif
