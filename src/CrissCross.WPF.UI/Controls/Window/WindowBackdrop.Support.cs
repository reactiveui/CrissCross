// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>Holds the rules for which Windows build can show which backdrop.</content>
public static partial class WindowBackdrop
{
    /// <summary>The first Windows 11 build, which shows Mica through the legacy window attribute.</summary>
    private const int MicaBuild = 22_000;

    /// <summary>The first Windows 11 build with the system backdrop attribute, which names each material.</summary>
    private const int SystemBackdropBuild = 22_523;

    /// <summary>Checks whether a Windows build can show a backdrop.</summary>
    /// <param name="backdropType">Type of the backdrop.</param>
    /// <param name="build">The Windows build number.</param>
    /// <returns>True if that build shows the named material itself, or needs none.</returns>
    internal static bool IsSupported(WindowBackdropType backdropType, int build) =>
        backdropType switch
        {
            WindowBackdropType.None => true,
            WindowBackdropType.Mica => build >= MicaBuild,
            WindowBackdropType.Auto or WindowBackdropType.Acrylic or WindowBackdropType.Tabbed => build >= SystemBackdropBuild,
            _ => false,
        };

    /// <summary>
    /// Checks whether a theme update has to clear the window background for a backdrop to show. Builds that only have
    /// the legacy Mica attribute keep their background, because clearing it breaks theme changes there.
    /// </summary>
    /// <param name="backdropType">Type of the backdrop.</param>
    /// <param name="build">The Windows build number.</param>
    /// <returns>True if the build shows the backdrop through the system backdrop attribute.</returns>
    internal static bool ClearsBackgroundOnThemeUpdate(WindowBackdropType backdropType, int build) =>
        backdropType != WindowBackdropType.None && build >= SystemBackdropBuild && IsSupported(backdropType, build);
}
