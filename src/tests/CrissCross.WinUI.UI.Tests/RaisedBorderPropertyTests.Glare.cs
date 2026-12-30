// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using NativeBorder = Microsoft.UI.Xaml.Controls.Border;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using NativeBorder = Microsoft.UI.Xaml.Controls.Border;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the glare and the layers of a <c>RaisedBorder</c>.</summary>
public sealed partial class RaisedBorderPropertyTests
{
    /// <summary>A masked glare keeps the shape of a radial brush, takes the shape of a radial mask on a solid color, and leaves a picture alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GlareBrush_WithARadialShape_KeepsItThroughTheMask()
    {
        const double Radius = 0.25D;

        // One stop of the brush and two of the mask.
        const int Stops = 3;
        var border = new RaisedBorder();
        var seen = string.Empty;

        await TestWindow.Show(border, () =>
        {
            var glare = TestWindow.Find<NativeBorder>(border, "PART_GlareBorder")!;
            var radial = new RadialGradientBrush { RadiusX = Radius };
            radial.GradientStops.Add(new() { Offset = 0D, Color = Microsoft.UI.Colors.White });
            var faded = new LinearGradientBrush();
            faded.GradientStops.Add(new() { Offset = 0D, Color = Microsoft.UI.Colors.White });
            faded.GradientStops.Add(new() { Offset = 1D, Color = Microsoft.UI.Colors.Transparent });

            border.GlareOpacityMask = faded;
            border.GlareBrush = radial;
            var shaped = glare.Background is RadialGradientBrush { RadiusX: Radius, GradientStops.Count: Stops };
            border.GlareBrush = new SolidColorBrush(Microsoft.UI.Colors.Red);
            border.GlareOpacityMask = radial;
            var masked = glare.Background is RadialGradientBrush { RadiusX: Radius };
            var picture = new ImageBrush();
            border.GlareBrush = picture;
            seen = $"{shaped} {masked} {ReferenceEquals(glare.Background, picture)}";
        });

        await Assert.That(seen).IsEqualTo("True True True");
    }

    /// <summary>A template without the rings still insets its middle by the minor border.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinorBorderThickness1_TemplateWithoutRings_InsetsTheMiddle()
    {
        const double Inset = 3D;
        var border = new RaisedBorder { Template = InlineTemplate.Of("<Border x:Name=\"PART_MainBorder\"/>") };
        var seen = default(Thickness);

        await TestWindow.Show(border, () =>
        {
            border.MinorBorderThickness1 = new(Inset);
            seen = TestWindow.Find<NativeBorder>(border, "PART_MainBorder")!.Margin;
        });

        await Assert.That(seen).IsEqualTo(new(Inset));
    }
}
