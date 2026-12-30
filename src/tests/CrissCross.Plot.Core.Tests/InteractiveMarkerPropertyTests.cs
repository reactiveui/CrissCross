// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Plottables.Interactive;
using CrissCross.Tests;
using static CrissCross.Plot.Core.Tests.InteractiveCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>InteractiveMarker</c>.</summary>
public sealed partial class InteractiveMarkerPropertyTests
{
    /// <summary>Checks the lines move to the pointer, and cannot be grabbed away from them or while hidden.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Lines_FollowThePointer()
    {
        var checks = PropertyCheck.Holds(Drags, static drag =>
        {
            var (low, length, across, toX, toY) = drag;
            var horizontal = new InteractiveHorizontalLine { Y = low };
            var vertical = new InteractiveVerticalLine { X = across };
            var marker = new InteractiveMarker { Point = new(across, low) };
            var away = InteractiveCases.Around(across + length, low + length);

            var ok = horizontal.GetHandle(away) is null && vertical.GetHandle(away) is null && marker.GetHandle(away) is null;
            ok &= InteractiveCases.Drag(horizontal, InteractiveCases.Around(across, low), new(toX, toY)) && InteractiveCases.Same(horizontal.Y, toY);
            ok &= InteractiveCases.Drag(vertical, InteractiveCases.Around(across, low), new(toX, toY)) && InteractiveCases.Same(vertical.X, toX);
            ok &= InteractiveCases.Drag(marker, InteractiveCases.Around(across, low), new(toX, toY)) && InteractiveCases.Same(marker.X, toX) && InteractiveCases.Same(marker.Y, toY);
            ok &= horizontal.GetAxisLimits().Bottom <= toY && vertical.GetAxisLimits().Left <= toX && InteractiveCases.Same(marker.GetAxisLimits().Top, toY);

            horizontal.IsVisible = false;
            vertical.IsVisible = false;
            marker.IsVisible = false;
            return ok
                && horizontal.GetHandle(InteractiveCases.Around(across, toY)) is null
                && vertical.GetHandle(InteractiveCases.Around(toX, low)) is null
                && marker.GetHandle(InteractiveCases.Around(toX, toY)) is null;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
