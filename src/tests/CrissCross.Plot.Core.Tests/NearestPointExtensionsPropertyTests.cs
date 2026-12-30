// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Property tests for searching data sources within the usual distance.</summary>
public sealed class NearestPointExtensionsPropertyTests
{
    /// <summary>The largest position searched.</summary>
    private const int Far = 1000;

    /// <summary>Checks both searches use the usual distance wherever the mouse is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Searches_UseTheUsualDistance()
    {
        var checks = PropertyCheck.Holds(Gen.Int[-Far, Far], static position =>
        {
            var recorder = new DistanceRecorder();
            Coordinates mouse = new(position, position);
            _ = ((IScatterSource)recorder).GetNearestX(mouse, default);
            var scatter = recorder.Distance;
            _ = ((ISignalXYSource)recorder).GetNearest(mouse, default);
            return scatter.CompareTo(NearestPointExtensions.DefaultDistance) == 0 && recorder.Distance.CompareTo(NearestPointExtensions.DefaultDistance) == 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
