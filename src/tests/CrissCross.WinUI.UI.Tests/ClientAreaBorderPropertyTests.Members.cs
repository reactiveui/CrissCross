// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
#if REACTIVE_SHIM
using ApplicationThemeManager = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationThemeManager;
using ClientAreaBorder = CrissCross.Reactive.WinUI.UI.Controls.ClientAreaBorder;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ApplicationThemeManager = CrissCross.WinUI.UI.Appearance.ApplicationThemeManager;
using ClientAreaBorder = CrissCross.WinUI.UI.Controls.ClientAreaBorder;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>ClientAreaBorder</c>.</summary>
public sealed partial class ClientAreaBorderPropertyTests
{
    /// <summary>The frame is symmetric, and the frame of a chrome is the resize frame plus the padded border.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WindowChromeNonClientFrameThickness_IsTheResizeFramePlusThePaddedBorder() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ClientAreaBorder(),
            Gen.Int[0, 3],
            static (border, _) =>
            {
                var resize = ClientAreaBorder.ResizeFrameBorderThickness;
                var padded = border.PaddedBorderThickness;
                var whole = border.WindowChromeNonClientFrameThickness;
                return DoubleComparison.AreClose(resize.Left, resize.Right) && DoubleComparison.AreClose(resize.Top, resize.Bottom) && resize.Left > 0
                    && DoubleComparison.AreClose(padded.Left, padded.Right) && padded.Left >= 0
                    && whole == new Thickness(
                        resize.Left + padded.Left,
                        resize.Top + padded.Top,
                        resize.Right + padded.Right,
                        resize.Bottom + padded.Bottom);
            })).IsTrue();

    /// <summary>A shown border takes the theme of the application.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplicationTheme_IsTheThemeOfTheApplication() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Int[100, 400],
            static (panel, width) =>
            {
                var border = new ClientAreaBorder { Width = width };
                _ = ShownSamples.Place(panel, border);
                return border.ApplicationTheme == ApplicationThemeManager.GetAppTheme();
            })).IsTrue();
}
