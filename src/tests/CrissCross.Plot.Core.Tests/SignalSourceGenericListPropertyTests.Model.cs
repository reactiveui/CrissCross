// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SignalSourceGenericList</c>.</summary>
public sealed partial class SignalSourceGenericListPropertyTests
{
    /// <summary>Checks <c>SignalSourceGenericList</c> places each sample and answers for those it shows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SampleQueries_MatchAPlainModel()
    {
        var checks = PropertyCheck.Holds(SampledSignalChecks.Scenes, static scene =>
            Unshared(Make(scene), scene));
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each column of pixels of <c>SignalSourceGenericList</c> holds the samples that fall in it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetPixelColumn_HoldsTheSamplesInTheColumn()
    {
        var checks = PropertyCheck.HoldsForSlowRule(SampledSignalChecks.Scenes, static scene =>
            SampledSignalChecks.DrawsColumns(Make(scene), scene));
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a source shares no pixels between columns and agrees with the model.</summary>
    /// <param name="source">The source.</param>
    /// <param name="scene">The scene.</param>
    /// <returns>Whether it does.</returns>
    private static bool Unshared(SignalSourceGenericList<double> source, in SampledSignalChecks.Scene scene) =>
        !source.UsePixelOverlap && SampledSignalChecks.MatchesModel(source, scene);

    /// <summary>Makes the source of a scene.</summary>
    /// <param name="scene">The scene.</param>
    /// <returns>The source.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static SignalSourceGenericList<double> Make(in SampledSignalChecks.Scene scene) => new(new List<double>(scene.Ys), scene.Period);
}
