// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>ScatterSourceGenericList</c>.</summary>
public sealed class ScatterSourceGenericListPropertyTests
{
    /// <summary>Checks <c>ScatterSourceGenericList</c> gives the points it shows and the limits round them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetScatterPointsAndGetLimits_MatchThePoints()
    {
        var checks = PropertyCheck.Holds(ScatterModelChecks.Scenes, static scene =>
            ScatterModelChecks.ShowsItsPoints(Make(scene), scene));
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the nearest point searches of <c>ScatterSourceGenericList</c> against a search of every point.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetNearestAndGetNearestX_MatchASearch()
    {
        var checks = PropertyCheck.HoldsForSlowRule(ScatterModelChecks.Scenes, static scene =>
            ScatterModelChecks.FindsTheNearest(Make(scene), scene));
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Makes the source of a scene.</summary>
    /// <param name="scene">The scene.</param>
    /// <returns>The source.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static ScatterSourceGenericList<double, double> Make(in ScatterModelChecks.Scene scene) =>
        new([.. Array.ConvertAll(scene.Points, static point => point.X)], [.. Array.ConvertAll(scene.Points, static point => point.Y)]);
}
