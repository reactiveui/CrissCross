// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks where measured text sits for each alignment.</summary>
public sealed partial class MeasuredTextPropertyTests
{
    /// <summary>The largest side of the text.</summary>
    private const int Maximum = 200;

    /// <summary>Checks the rectangle has the measured size and hangs from the point the alignment names.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Rect_HasTheSize_AndHoldsItsAnchor()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, Maximum], Gen.Int[1, Maximum], Gen.Enum<Alignment>(), Drawn.Of), static input =>
        {
            var (width, height, alignment) = input;
            MeasuredText text = new() { Size = new(width, height), VerticalOffset = 0, Bottom = 0 };
            var rect = text.Rect(alignment);
            var left = -width * alignment.HorizontalFraction();
            var top = -height * (1 - alignment.VerticalFraction());
            return Exactly.Same(text.Width, width) && Exactly.Same(text.Height, height)
                && Exactly.Same(rect.Width, width) && Exactly.Same(rect.Height, height)
                && Exactly.Same(rect.Left, left) && Exactly.Same(rect.Top, top);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks measured text is placed according to its alignment.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MeasuredText_IsPlacedByAlignment()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[1, ValueCases.Most], Gen.Enum<Alignment>(), Drawn.Of), static input =>
        {
            var (size, alignment) = input;
            using var paint = Paint.NewDisposablePaint();
            LabelStyle style = new() { FontSize = size, Text = "one\ntwo words" };
            style.ApplyToPaint(paint);
            var measured = style.Measure(paint);
            var rect = measured.Rect(alignment);
            return measured.LineHeight > 0 && measured.LineWidths.Length == 1 + 1 && measured.Height >= measured.LineHeight
                && measured.Bottom > 0 && !float.IsNaN(measured.VerticalOffset)
                && ValueCases.Near(rect.Width, measured.Width) && ValueCases.Near(rect.Height, measured.Height);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
