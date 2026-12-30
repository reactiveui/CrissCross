// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using WindowsClassicColors = CrissCross.Plot.NamedColors.WindowsClassicColors;

namespace CrissCross.Plot.Core.Tests;

/// <summary>The members of <c>WindowsClassicColors</c> with their names.</summary>
public sealed partial class WindowsClassicColorsPropertyTests
{
    /// <summary>Gets the colors of <c>WindowsClassicColors</c> with their names.</summary>
    /// <returns>The colors.</returns>
    internal static NamedColor[] Members() =>
    [
        .. SomeWindowsClassicColors1(),
    ];

    /// <summary>Gets some colors of <c>WindowsClassicColors</c>.</summary>
    /// <returns>The items.</returns>
    private static NamedColor[] SomeWindowsClassicColors1() =>
    [
        new(nameof(WindowsClassicColors.ActiveBorder), WindowsClassicColors.ActiveBorder),
        new(nameof(WindowsClassicColors.ActiveCaption), WindowsClassicColors.ActiveCaption),
        new(nameof(WindowsClassicColors.AppWorkspace), WindowsClassicColors.AppWorkspace),
        new(nameof(WindowsClassicColors.Background), WindowsClassicColors.Background),
        new(nameof(WindowsClassicColors.ButtonFace), WindowsClassicColors.ButtonFace),
        new(nameof(WindowsClassicColors.ButtonHighlight), WindowsClassicColors.ButtonHighlight),
        new(nameof(WindowsClassicColors.ButtonShadow), WindowsClassicColors.ButtonShadow),
        new(nameof(WindowsClassicColors.ButtonText), WindowsClassicColors.ButtonText),
        new(nameof(WindowsClassicColors.CaptionText), WindowsClassicColors.CaptionText),
        new(nameof(WindowsClassicColors.GrayText), WindowsClassicColors.GrayText),
        new(nameof(WindowsClassicColors.Highlight), WindowsClassicColors.Highlight),
        new(nameof(WindowsClassicColors.HighlightText), WindowsClassicColors.HighlightText),
        new(nameof(WindowsClassicColors.InactiveBorder), WindowsClassicColors.InactiveBorder),
        new(nameof(WindowsClassicColors.InactiveCaption), WindowsClassicColors.InactiveCaption),
        new(nameof(WindowsClassicColors.InactiveCaptionText), WindowsClassicColors.InactiveCaptionText),
        new(nameof(WindowsClassicColors.InfoBackground), WindowsClassicColors.InfoBackground),
        new(nameof(WindowsClassicColors.InfoText), WindowsClassicColors.InfoText),
        new(nameof(WindowsClassicColors.Menu), WindowsClassicColors.Menu),
        new(nameof(WindowsClassicColors.MenuText), WindowsClassicColors.MenuText),
        new(nameof(WindowsClassicColors.Scrollbar), WindowsClassicColors.Scrollbar),
        new(nameof(WindowsClassicColors.ThreeDDarkShadow), WindowsClassicColors.ThreeDDarkShadow),
        new(nameof(WindowsClassicColors.ThreeDFace), WindowsClassicColors.ThreeDFace),
        new(nameof(WindowsClassicColors.ThreeDHighlight), WindowsClassicColors.ThreeDHighlight),
        new(nameof(WindowsClassicColors.ThreeDLightShadow), WindowsClassicColors.ThreeDLightShadow),
        new(nameof(WindowsClassicColors.ThreeDShadow), WindowsClassicColors.ThreeDShadow),
        new(nameof(WindowsClassicColors.Window), WindowsClassicColors.Window),
        new(nameof(WindowsClassicColors.WindowFrame), WindowsClassicColors.WindowFrame),
        new(nameof(WindowsClassicColors.WindowText), WindowsClassicColors.WindowText),
    ];
}
