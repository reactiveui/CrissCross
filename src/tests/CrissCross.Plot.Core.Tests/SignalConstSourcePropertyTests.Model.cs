// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.DataSources;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.SharedRemainingContractCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SignalConstSource</c>.</summary>
public sealed partial class SignalConstSourcePropertyTests
{
    /// <summary>Checks <c>SignalConstSource</c> places each sample and answers for those it shows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SampleQueries_MatchAPlainModel()
    {
        var checks = PropertyCheck.Holds(SampledSignalChecks.Scenes, static scene =>
            Unshared(Make(scene), scene));
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks each column of pixels of <c>SignalConstSource</c> holds the samples that fall in it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetPixelColumn_HoldsTheSamplesInTheColumn()
    {
        var checks = PropertyCheck.HoldsForSlowRule(SampledSignalChecks.Scenes, static scene =>
            SampledSignalChecks.DrawsColumns(Make(scene), scene));
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks signal sources hold their data and find positions in it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SignalSources_HoldTheirData()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(Gen.Int[SharedRemainingContractCases.Half, SharedRemainingContractCases.Most], Gen.Int[0, SharedRemainingContractCases.Most], Drawn.Of),
            static input =>
        {
            var (count, pick) = input;
            var xs = new double[count];
            var ys = new double[count];
            for (var index = 0; index < count; index++)
            {
                xs[index] = index;
                ys[index] = index * SharedRemainingContractCases.Half;
            }

            var at = pick % count;
            SignalXYSourceGenericArray<double, double> array = new(xs, ys);
            SignalXYSourceGenericList<double, double> list = new(xs, ys);
            ExposedSignal signal = new(ys);
            SignalConstSource<double> constant = new(ys, 1);
            var ok = ReferenceEquals(array.Xs, xs) && ReferenceEquals(array.Ys, ys) && array.Count == count && list.Count == count && signal.Holds(ys)
                && constant.SegmentedTree.SourceArray.Count == count;
            IndexRange whole = new(0, count - 1);
            return ok && array.GetIndex(at) == at && array.GetIndex(at, whole) == at && list.GetIndex(at) == at && list.GetIndex(at, whole) == at;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a source shares no pixels between columns and agrees with the model.</summary>
    /// <param name="source">The source.</param>
    /// <param name="scene">The scene.</param>
    /// <returns>Whether it does.</returns>
    private static bool Unshared(SignalConstSource<double> source, in SampledSignalChecks.Scene scene) =>
        !source.UsePixelOverlap && SampledSignalChecks.MatchesModel(source, scene);

    /// <summary>Makes the source of a scene.</summary>
    /// <param name="scene">The scene.</param>
    /// <returns>The source.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static SignalConstSource<double> Make(in SampledSignalChecks.Scene scene) => new(scene.Ys, scene.Period);
}
