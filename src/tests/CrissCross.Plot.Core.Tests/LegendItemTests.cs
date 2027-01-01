// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>LegendItem</c>.</summary>
public sealed class LegendItemTests
{
    /// <summary>Checks an item that was given nothing has an empty label in the middle, no lines, and keeps each style once it is read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Styles_AreMadeOnceWhenFirstRead()
    {
        LegendItem item = new() { LabelText = string.Empty };

        await Assert.That(item.LabelText).IsEqualTo(string.Empty);
        await Assert.That(item.LabelStyle.Alignment).IsEqualTo(Alignment.MiddleLeft);
        await Assert.That(item.LabelStyle).IsSameReferenceAs(item.LabelStyle);
        await Assert.That(item.LineStyle).IsSameReferenceAs(item.LineStyle);
        await Assert.That(item.FillStyle).IsSameReferenceAs(item.FillStyle);
        await Assert.That(item.OutlineStyle).IsSameReferenceAs(item.OutlineStyle);
        await Assert.That(item.MarkerStyle).IsSameReferenceAs(item.MarkerStyle);
        await Assert.That(item.ArrowStyle).IsSameReferenceAs(item.ArrowStyle);
        await Assert.That(item.LineWidth + item.OutlineWidth).IsEqualTo(0);
    }

    /// <summary>Checks a label text can be set, and taken away again from a style that is in use.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LabelText_IsTheTextOfTheStyle()
    {
        LabelStyle style = new() { Text = nameof(LabelStyle) };
        LegendItem item = new() { LabelText = nameof(LegendItem) };
        var made = item.LabelStyle.Text;
        item.LabelStyle = style;
        var given = item.LabelText;
        item.LabelText = string.Empty;

        await Assert.That(made).IsEqualTo(nameof(LegendItem));
        await Assert.That(given).IsEqualTo(nameof(LabelStyle));
        await Assert.That(style.Text).IsEqualTo(string.Empty);
    }

    /// <summary>Checks a decorator passes everything to the item it wraps.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Decorator_PassesToItsItem()
    {
        using var plot = new Plot();
        var signal = plot.Add.Signal(SharedShortFormCases.SampleValues);
        DraggablePlottableDecorator decorator = new(signal);
        plot.PlottableList.Add(decorator);
        Axes axes = new() { XAxis = plot.Axes.Bottom, YAxis = plot.Axes.Left };
        decorator.Axes = axes;
        decorator.IsVisible = false;
        var hidden = signal.IsVisible;
        decorator.IsVisible = true;
        _ = plot.GetImage(SharedShortFormCases.Size, SharedShortFormCases.Size);

        await Assert.That(hidden).IsFalse();
        await Assert.That(decorator.IsVisible).IsTrue();
        await Assert.That(signal.Axes).IsSameReferenceAs(axes);
        await Assert.That(decorator.Axes).IsSameReferenceAs(axes);
        await Assert.That(decorator.GetAxisLimits()).IsEqualTo(signal.GetAxisLimits());
        await Assert.That(((LegendItem[])[.. decorator.LegendItems]).Length).IsEqualTo(((LegendItem[])[.. signal.LegendItems]).Length);
        await Assert.That(decorator.IsHit(signal.Axes.GetPixel(new(0, 1)), SharedShortFormCases.Pixels)).IsTrue();
    }
}
