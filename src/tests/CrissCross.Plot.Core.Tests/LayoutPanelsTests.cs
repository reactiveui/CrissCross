// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.AxisPanels;
using CrissCross.Plot.LayoutEngines;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests the sizes and places of the panels around the data area.</summary>
public sealed class LayoutPanelsTests
{
    /// <summary>The left and top of the data area.</summary>
    private const int Near = 100;

    /// <summary>The right and bottom of the data area.</summary>
    private const int Far = 200;

    /// <summary>The size of the panel.</summary>
    private const int Size = 20;

    /// <summary>The space between the data area and the panel.</summary>
    private const int Offset = 5;

    /// <summary>Verifies each edge places its panel outside the data area.</summary>
    /// <param name="edge">The edge.</param>
    /// <param name="left">The expected left.</param>
    /// <param name="right">The expected right.</param>
    /// <param name="bottom">The expected bottom.</param>
    /// <param name="top">The expected top.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(Edge.Left, 75F, 95F, 200F, 100F)]
    [Arguments(Edge.Right, 205F, 225F, 200F, 100F)]
    [Arguments(Edge.Bottom, 100F, 200F, 225F, 205F)]
    [Arguments(Edge.Top, 100F, 200F, 95F, 75F)]
    public async Task GetRect_PlacesThePanelBesideTheData(Edge edge, float left, float right, float bottom, float top)
    {
        var rect = LayoutPanels.GetRect(edge, new(Near, Far, Far, Near), Size, Offset);

        await Assert.That(rect).IsEqualTo(new(left, right, bottom, top));
    }

    /// <summary>Verifies an edge that does not exist is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetRect_UnknownEdge_Throws() =>
        await Assert.That(static () => LayoutPanels.GetRect((Edge)int.MaxValue, new(0, 1, 1, 0), 1, 0)).Throws<ArgumentOutOfRangeException>();

    /// <summary>Verifies an unchanged arrangement keeps the dictionaries of the last drawing, and one changed panel replaces them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Arrange_KeepsTheLastDictionariesUntilAPanelChanges()
    {
        using var plot = new Plot();
        using var paint = Paint.NewDisposablePaint();
        var left = plot.Axes.Left;
        var panels = plot.Axes.CurrentPanels();
        left.MinimumSize = Size;
        left.MaximumSize = Size;
        var first = LayoutPanels.Arrange(panels, paint, default);
        Layout drawn = new(default, default, first.Sizes, first.Offsets);

        var same = LayoutPanels.Arrange(panels, paint, in drawn);
        left.MinimumSize = Far;
        left.MaximumSize = Far;
        var changed = LayoutPanels.Arrange(panels, paint, in drawn);

        using (Assert.Multiple())
        {
            await Assert.That(ReferenceEquals(same.Sizes, first.Sizes)).IsTrue();
            await Assert.That(ReferenceEquals(same.Offsets, first.Offsets)).IsTrue();
            await Assert.That(same.Used).IsEqualTo(first.Used);
            await Assert.That(changed.Sizes[left]).IsEqualTo(Far);
            await Assert.That(first.Sizes[left]).IsEqualTo(Size);

            // The only panel of its edge still touches the data area.
            await Assert.That(ReferenceEquals(changed.Offsets, first.Offsets)).IsTrue();
            await Assert.That(changed.Used.Left).IsEqualTo(Far);
        }
    }

    /// <summary>Verifies more panels than fit on the stack are arranged like the public steps do it.</summary>
    /// <param name="count">The number of added axes.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0)]
    [Arguments(40)]
    public async Task Arrange_AgreesWithMeasuringAndThenStacking(int count)
    {
        using var plot = new Plot();
        using var paint = Paint.NewDisposablePaint();
        for (var index = 0; index < count; index++)
        {
            var axis = plot.Axes.AddRightAxis();
            axis.MinimumSize = index;
            axis.MaximumSize = index;
        }

        var panels = plot.Axes.GetPanels();
        var arranged = LayoutPanels.Arrange(panels, paint, default);
        var sizes = LayoutPanels.Measure(panels, paint);
        var sizesOfASequence = LayoutPanels.Measure(OneByOne(panels), paint);
        var offsets = LayoutPanels.GetOffsets(panels, sizes);

        await Assert.That(arranged.Sizes).IsEquivalentTo(sizes);
        await Assert.That(arranged.Sizes).IsEquivalentTo(sizesOfASequence);
        await Assert.That(arranged.Offsets).IsEquivalentTo(offsets);
    }

    /// <summary>Verifies a dictionary with another panel in it is not kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Keep_AnotherPanel_MakesANewDictionary()
    {
        IPanel[] panels = [new LeftAxis()];
        Dictionary<IPanel, float> other = new() { [new LeftAxis()] = Size };

        var kept = LayoutPanels.Keep(panels, [Size], other);

        await Assert.That(ReferenceEquals(kept, other)).IsFalse();
        await Assert.That(kept[panels[0]]).IsEqualTo(Size);
    }

    /// <summary>Verifies absent panels and sizes are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AbsentArguments_Throw()
    {
        using var paint = Paint.NewDisposablePaint();
        var measuring = paint;

        using (Assert.Multiple())
        {
            await Assert.That(() => LayoutPanels.Measure(null!, measuring)).Throws<ArgumentNullException>();
            await Assert.That(static () => LayoutPanels.GetOffsets(null!, [])).Throws<ArgumentNullException>();
            await Assert.That(static () => LayoutPanels.GetOffsets([], null!)).Throws<ArgumentNullException>();
        }
    }

    /// <summary>Gives panels as a sequence that does not know its length.</summary>
    /// <param name="panels">The panels.</param>
    /// <returns>The sequence.</returns>
    private static IEnumerable<IPanel> OneByOne(IPanel[] panels)
    {
        foreach (var panel in panels)
        {
            yield return panel;
        }
    }
}
