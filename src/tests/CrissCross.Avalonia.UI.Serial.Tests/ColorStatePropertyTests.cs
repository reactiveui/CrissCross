// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Windows.Input;
using Avalonia;
using Avalonia.Input;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif
using static CrissCross.Avalonia.UI.Tests.LinkAndValuePropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ColorState</c>.</summary>
public sealed partial class ColorStatePropertyTests
{
    /// <summary>Checks points, rectangles and colour parts give back what they were made from.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task SmallValues_GiveBackTheirParts()
    {
        var part = Gen.Double[0, 1];

        Gen.Select(part, part, part, part, Drawn.Of).Sample(static (a, b, c, d) =>
        {
            var point = new WindowsAutomationPoint(a, b);
            var rect = new WindowsAutomationRect(a, b, c, d);
            var rgb = new ColorState.RgbColorComponents(a, b, c);
            var hsv = new ColorState.HsvColorComponents(a, b, c);
            var hsl = new ColorState.HslColorComponents(a, b, c);
            var colour = new ColorState(rgb, d, hsv, hsl);
            double x = 0;
            double y = 0;
            double width = 0;
            double height = 0;
            point.Deconstruct(out x, out y);
            var isPoint = x.CompareTo(a) == 0 && y.CompareTo(b) == 0;
            rect.Deconstruct(out x, out y, out width, out height);
            var isRect = Every.One(x.CompareTo(a) == 0, y.CompareTo(b) == 0, width.CompareTo(c) == 0, height.CompareTo(d) == 0, rect.X.CompareTo(a) == 0, rect.Y.CompareTo(b) == 0);
            rgb.Deconstruct(out x, out y, out width);
            var isRgb = x.CompareTo(a) == 0 && y.CompareTo(b) == 0 && width.CompareTo(c) == 0;
            hsv.Deconstruct(out x, out y, out width);
            var isHsv = x.CompareTo(a) == 0 && y.CompareTo(b) == 0 && width.CompareTo(c) == 0;
            hsl.Deconstruct(out x, out y, out width);
            var isHsl = x.CompareTo(a) == 0 && y.CompareTo(b) == 0 && width.CompareTo(c) == 0;
            return Every.One(
                isPoint && isRect,
                isRgb && isHsv && isHsl,
                colour.A.CompareTo(d) == 0,
                colour.RGB_R.CompareTo(a) == 0 && colour.HSV_S.CompareTo(b) == 0 && colour.HSL_L.CompareTo(c) == 0);
        });

        await Assert.That(new WindowsAutomationPoint(1, 0).X).IsGreaterThan(0);
    }
}
