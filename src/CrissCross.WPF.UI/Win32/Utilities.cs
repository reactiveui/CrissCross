// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Win32;
#else
namespace CrissCross.WPF.UI.Win32;
#endif

/// <summary>Common Window utilities.</summary>
internal static class Utilities
{
    /// <summary>Provides the first Windows 11 build number.</summary>
    private const int Windows11InitialBuild = 22_000;

    /// <summary>Provides Windows 11 Insider build 22523.</summary>
    private const int Windows11InsiderBuild22523 = 22_523;

    /// <summary>Holds the operating system version used to check for Windows features.</summary>
    private static readonly Version _version =
        WindowsVersion.Read();

    /// <summary>Gets the Windows build number.</summary>
    internal static int Build => _version.Build;

    /// <summary>Checks a build for Windows 11 or later.</summary>
    /// <param name="build">The Windows build.</param>
    /// <returns>True from the first build of Windows 11.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool IsWindows11OrNewer(int build) => build >= Windows11InitialBuild;

    /// <summary>Checks for the builds that have the system backdrop and the current dark mode attribute.</summary>
    /// <param name="build">The Windows build.</param>
    /// <returns>True from build 22523.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool HasSystemBackdrop(int build) => build >= Windows11InsiderBuild22523;
}
