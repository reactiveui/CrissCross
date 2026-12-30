// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using WindowsVistaColors = CrissCross.Plot.NamedColors.WindowsVistaColors;

namespace CrissCross.Plot.Core.Tests;

/// <summary>The members of <c>WindowsVistaColors</c> with their names.</summary>
public sealed partial class WindowsVistaColorsPropertyTests
{
    /// <summary>Gets the colors of <c>WindowsVistaColors</c> with their names.</summary>
    /// <returns>The colors.</returns>
    internal static NamedColor[] Members() =>
    [
        .. SomeWindowsVistaColors1(),
    ];

    /// <summary>Gets some colors of <c>WindowsVistaColors</c>.</summary>
    /// <returns>The items.</returns>
    private static NamedColor[] SomeWindowsVistaColors1() =>
    [
        new(nameof(WindowsVistaColors.ActiveBorder), WindowsVistaColors.ActiveBorder),
        new(nameof(WindowsVistaColors.ActiveCaption), WindowsVistaColors.ActiveCaption),
        new(nameof(WindowsVistaColors.AppWorkspace), WindowsVistaColors.AppWorkspace),
        new(nameof(WindowsVistaColors.Background), WindowsVistaColors.Background),
        new(nameof(WindowsVistaColors.ButtonFace), WindowsVistaColors.ButtonFace),
        new(nameof(WindowsVistaColors.ButtonHighlight), WindowsVistaColors.ButtonHighlight),
        new(nameof(WindowsVistaColors.ButtonShadow), WindowsVistaColors.ButtonShadow),
        new(nameof(WindowsVistaColors.ButtonText), WindowsVistaColors.ButtonText),
        new(nameof(WindowsVistaColors.CaptionText), WindowsVistaColors.CaptionText),
        new(nameof(WindowsVistaColors.GrayText), WindowsVistaColors.GrayText),
        new(nameof(WindowsVistaColors.Highlight), WindowsVistaColors.Highlight),
        new(nameof(WindowsVistaColors.HighlightText), WindowsVistaColors.HighlightText),
        new(nameof(WindowsVistaColors.InactiveBorder), WindowsVistaColors.InactiveBorder),
        new(nameof(WindowsVistaColors.InactiveCaption), WindowsVistaColors.InactiveCaption),
        new(nameof(WindowsVistaColors.InactiveCaptionText), WindowsVistaColors.InactiveCaptionText),
        new(nameof(WindowsVistaColors.InfoBackground), WindowsVistaColors.InfoBackground),
        new(nameof(WindowsVistaColors.InfoText), WindowsVistaColors.InfoText),
        new(nameof(WindowsVistaColors.Menu), WindowsVistaColors.Menu),
        new(nameof(WindowsVistaColors.MenuText), WindowsVistaColors.MenuText),
        new(nameof(WindowsVistaColors.Scrollbar), WindowsVistaColors.Scrollbar),
        new(nameof(WindowsVistaColors.ThreeDDarkShadow), WindowsVistaColors.ThreeDDarkShadow),
        new(nameof(WindowsVistaColors.ThreeDFace), WindowsVistaColors.ThreeDFace),
        new(nameof(WindowsVistaColors.ThreeDHighlight), WindowsVistaColors.ThreeDHighlight),
        new(nameof(WindowsVistaColors.ThreeDLightShadow), WindowsVistaColors.ThreeDLightShadow),
        new(nameof(WindowsVistaColors.ThreeDShadow), WindowsVistaColors.ThreeDShadow),
        new(nameof(WindowsVistaColors.Window), WindowsVistaColors.Window),
        new(nameof(WindowsVistaColors.WindowFrame), WindowsVistaColors.WindowFrame),
        new(nameof(WindowsVistaColors.WindowText), WindowsVistaColors.WindowText),
    ];
}
