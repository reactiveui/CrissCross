// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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
}
