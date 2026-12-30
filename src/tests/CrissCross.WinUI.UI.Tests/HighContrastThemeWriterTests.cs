// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text.Json;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Animations;
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.BBCode;
using CrissCross.Reactive.WinUI.UI.Hardware;
using CrissCross.Reactive.WinUI.UI.Markup;
using CrissCross.Reactive.WinUI.UI.Storage;
using CrissCross.Reactive.WinUI.UI.TaskBar;
using Border = Microsoft.UI.Xaml.Controls.Border;
using FontIcon = Microsoft.UI.Xaml.Controls.FontIcon;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using Image = Microsoft.UI.Xaml.Controls.Image;
using TextBox = Microsoft.UI.Xaml.Controls.TextBox;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Animations;
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.BBCode;
using CrissCross.WinUI.UI.Hardware;
using CrissCross.WinUI.UI.Markup;
using CrissCross.WinUI.UI.Storage;
using CrissCross.WinUI.UI.TaskBar;
using Border = Microsoft.UI.Xaml.Controls.Border;
using FontIcon = Microsoft.UI.Xaml.Controls.FontIcon;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using Image = Microsoft.UI.Xaml.Controls.Image;
using TextBox = Microsoft.UI.Xaml.Controls.TextBox;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>HighContrastThemeWriter</c>.</summary>
public sealed class HighContrastThemeWriterTests
{
    /// <summary>Colors pass between solid and gradient brushes, and other objects are left alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CopyColors_CopiesBetweenBrushes()
    {
        const double Half = 0.5;
        var red = Color.FromArgb(byte.MaxValue, byte.MaxValue, 0, 0);
        var solid = new SolidColorBrush(red) { Opacity = Half };
        var target = new SolidColorBrush();
        HighContrastThemeWriter.CopyColors(solid, target);
        var gradient = new LinearGradientBrush { GradientStops = [new() { Color = default }, new() { Color = default }] };
        HighContrastThemeWriter.CopyColors(solid, gradient);
        var second = new LinearGradientBrush { GradientStops = [new() { Color = default }] };
        HighContrastThemeWriter.CopyColors(gradient, second);
        HighContrastThemeWriter.CopyColors(solid, "not a brush");
        HighContrastThemeWriter.Write(new(), false);
        await Assert.That((target.Color == red && DoubleComparison.AreClose(target.Opacity, Half)
                && gradient.GradientStops[1].Color == red && second.GradientStops[0].Color == red)).IsTrue();
    }
}
