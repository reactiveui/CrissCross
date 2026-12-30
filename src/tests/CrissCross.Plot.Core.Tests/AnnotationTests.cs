// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <c>Annotation</c>.</summary>
public sealed class AnnotationTests
{
    /// <summary>Checks an annotation is placed by its alignment, whatever the view.</summary>
    /// <param name="alignment">The alignment.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(typeof(DrawnStyleCases), nameof(DrawnStyleCases.Alignments))]
    public async Task Annotation_IsPlacedByAlignment(Alignment alignment)
    {
        using var plot = Picture.Blank();
        var note = plot.Add.Annotation("MM", alignment);
        note.LabelFontColor = DrawnStyleCases.Ink;
        note.LabelBackgroundColor = Colors.Transparent;
        note.LabelBorderColor = Colors.Transparent;
        var first = Picture.Of(plot).Find(DrawnStyleCases.Ink);
        plot.Axes.SetLimits(0, 1, 0, 1);
        var moved = Picture.Of(plot).Find(DrawnStyleCases.Ink);
        var name = alignment.ToString();
        var across = (first.Second + first.Third) / DrawnStyleCases.Near;
        var down = (first.Fourth + first.Fifth) / DrawnStyleCases.Near;
        const int middle = Picture.Side / DrawnStyleCases.Near;
        const int reach = Picture.Data / (DrawnStyleCases.Near + DrawnStyleCases.Near);
        var column = DrawnStyleCases.Side(name.EndsWith("Left", StringComparison.Ordinal), name.EndsWith("Right", StringComparison.Ordinal));
        var row = DrawnStyleCases.Side(name.StartsWith("Upper", StringComparison.Ordinal), name.StartsWith("Lower", StringComparison.Ordinal));
        await Assert.That(first.First).IsGreaterThan(0);
        await Assert.That(moved).IsEqualTo(first);
        await Assert.That((across - middle) / reach).IsEqualTo(column);
        await Assert.That((down - middle) / reach).IsEqualTo(row);
    }
}
