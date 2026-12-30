// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text.Json;
using CsCheck;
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

/// <summary>Checks the rules of <c>HighContrastThemeWriter</c>.</summary>
public sealed class HighContrastThemeWriterPropertyTests
{
    /// <summary>As many gradient stops as both brushes have take the colors of the source.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CopyColors_CopiesTheCommonStops() =>
        await Assert.That(await UiProperty.Sample(
            static () => 0,
            Gen.Select(Gen.Byte.Array[0, 4], Gen.Int[0, 4], Drawn.Of),
            static (_, value) =>
            {
                var (reds, count) = value;
                var source = new LinearGradientBrush();
                foreach (var red in reds)
                {
                    source.GradientStops.Add(new() { Color = Color.FromArgb(byte.MaxValue, red, 0, 0) });
                }

                var target = new LinearGradientBrush();
                for (var i = 0; i < count; i++)
                {
                    target.GradientStops.Add(new() { Color = default });
                }

                HighContrastThemeWriter.CopyColors(source, target);
                for (var i = 0; i < count; i++)
                {
                    if (target.GradientStops[i].Color != (i < reds.Length ? source.GradientStops[i].Color : default))
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();
}
