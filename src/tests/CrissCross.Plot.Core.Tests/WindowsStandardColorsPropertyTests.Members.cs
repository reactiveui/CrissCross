// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using WindowsStandardColors = CrissCross.Plot.NamedColors.WindowsStandardColors;

namespace CrissCross.Plot.Core.Tests;

/// <summary>The members of <c>WindowsStandardColors</c> with their names.</summary>
public sealed partial class WindowsStandardColorsPropertyTests
{
    /// <summary>Gets the colors of <c>WindowsStandardColors</c> with their names.</summary>
    /// <returns>The colors.</returns>
    internal static NamedColor[] Members() =>
    [
        .. SomeWindowsStandardColors1(),
    ];

    /// <summary>Gets some colors of <c>WindowsStandardColors</c>.</summary>
    /// <returns>The items.</returns>
    private static NamedColor[] SomeWindowsStandardColors1() =>
    [
        new(nameof(WindowsStandardColors.ActiveBorder), WindowsStandardColors.ActiveBorder),
        new(nameof(WindowsStandardColors.ActiveCaption), WindowsStandardColors.ActiveCaption),
        new(nameof(WindowsStandardColors.AppWorkspace), WindowsStandardColors.AppWorkspace),
        new(nameof(WindowsStandardColors.Background), WindowsStandardColors.Background),
        new(nameof(WindowsStandardColors.ButtonFace), WindowsStandardColors.ButtonFace),
        new(nameof(WindowsStandardColors.ButtonHighlight), WindowsStandardColors.ButtonHighlight),
        new(nameof(WindowsStandardColors.ButtonShadow), WindowsStandardColors.ButtonShadow),
        new(nameof(WindowsStandardColors.ButtonText), WindowsStandardColors.ButtonText),
        new(nameof(WindowsStandardColors.CaptionText), WindowsStandardColors.CaptionText),
        new(nameof(WindowsStandardColors.GrayText), WindowsStandardColors.GrayText),
        new(nameof(WindowsStandardColors.Highlight), WindowsStandardColors.Highlight),
        new(nameof(WindowsStandardColors.HighlightText), WindowsStandardColors.HighlightText),
        new(nameof(WindowsStandardColors.InactiveBorder), WindowsStandardColors.InactiveBorder),
        new(nameof(WindowsStandardColors.InactiveCaption), WindowsStandardColors.InactiveCaption),
        new(nameof(WindowsStandardColors.InactiveCaptionText), WindowsStandardColors.InactiveCaptionText),
        new(nameof(WindowsStandardColors.InfoBackground), WindowsStandardColors.InfoBackground),
        new(nameof(WindowsStandardColors.InfoText), WindowsStandardColors.InfoText),
        new(nameof(WindowsStandardColors.Menu), WindowsStandardColors.Menu),
        new(nameof(WindowsStandardColors.MenuText), WindowsStandardColors.MenuText),
        new(nameof(WindowsStandardColors.Scrollbar), WindowsStandardColors.Scrollbar),
        new(nameof(WindowsStandardColors.ThreeDDarkShadow), WindowsStandardColors.ThreeDDarkShadow),
        new(nameof(WindowsStandardColors.ThreeDFace), WindowsStandardColors.ThreeDFace),
        new(nameof(WindowsStandardColors.ThreeDHighlight), WindowsStandardColors.ThreeDHighlight),
        new(nameof(WindowsStandardColors.ThreeDLightShadow), WindowsStandardColors.ThreeDLightShadow),
        new(nameof(WindowsStandardColors.ThreeDShadow), WindowsStandardColors.ThreeDShadow),
        new(nameof(WindowsStandardColors.Window), WindowsStandardColors.Window),
        new(nameof(WindowsStandardColors.WindowFrame), WindowsStandardColors.WindowFrame),
        new(nameof(WindowsStandardColors.WindowText), WindowsStandardColors.WindowText),
    ];
}
