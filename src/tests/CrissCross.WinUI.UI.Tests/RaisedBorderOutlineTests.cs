// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the geometry of <see cref="RaisedBorderOutline"/>.</summary>
public sealed class RaisedBorderOutlineTests
{
    /// <summary>An inset with a different size at each edge.</summary>
    private static readonly Thickness Inset = new(1D, 2D, 3D, 4D);

    /// <summary>The two border layers are added, and an edge is never negative.</summary>
    /// <param name="outer">The outer thickness.</param>
    /// <param name="inner">The inner thickness.</param>
    /// <param name="expected">The expected thickness.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(2D, 3D, 5D)]
    [Arguments(2D, -1D, 1D)]
    [Arguments(2D, -3D, 0D)]
    public async Task Combine_AddsTheLayers(double outer, double inner, double expected) =>
        await Assert.That(RaisedBorderOutline.Combine(new(outer), new(inner))).IsEqualTo(new(expected));

    /// <summary>Each edge is added to the same edge of the other layer.</summary>
    /// <param name="left">The left edge.</param>
    /// <param name="top">The top edge.</param>
    /// <param name="right">The right edge.</param>
    /// <param name="bottom">The bottom edge.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(1D, 2D, 3D, 4D)]
    public async Task Combine_KeepsTheEdgesApart(double left, double top, double right, double bottom) =>
        await Assert
            .That(RaisedBorderOutline.Combine(new(left, top, right, bottom), new(1D)))
            .IsEqualTo(new(left + 1D, top + 1D, right + 1D, bottom + 1D));

    /// <summary>The outline lies inside the insets.</summary>
    /// <param name="width">The width of the control.</param>
    /// <param name="height">The height of the control.</param>
    /// <param name="right">The expected right edge.</param>
    /// <param name="bottom">The expected bottom edge.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(100D, 50D, 97D, 46D)]
    [Arguments(3D, 5D, 1D, 2D)]
    [Arguments(0D, 0D, 1D, 2D)]
    public async Task Create_LiesInsideTheInsets(double width, double height, double right, double bottom)
    {
        var outline = RaisedBorderOutline.Create(width, height, default, Inset);

        await Assert.That(outline).IsEqualTo(new(Inset.Left, Inset.Top, right, bottom, default));
    }

    /// <summary>The radii are limited to the space inside the insets, not to the control.</summary>
    /// <param name="size">The size of the control.</param>
    /// <param name="inset">The inset.</param>
    /// <param name="radius">The requested radius.</param>
    /// <param name="expected">The expected radius.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(40D, 5D, 20D, 15D)]
    [Arguments(40D, 5D, 10D, 10D)]
    public async Task Create_FitsTheRadiiInside(double size, double inset, double radius, double expected) =>
        await Assert.That(RaisedBorderOutline.Create(size, size, new(radius), new(inset)).Radii).IsEqualTo(new(expected));
}
