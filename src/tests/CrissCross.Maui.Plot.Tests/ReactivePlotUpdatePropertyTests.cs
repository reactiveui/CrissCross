// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="ReactivePlotUpdate"/>.</summary>
public sealed class ReactivePlotUpdatePropertyTests
{
    /// <summary>Checks an update keeps everything it was given, and every part counts when updates are compared.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Update_KeepsAndComparesEveryPart()
    {
        var parts = Gen.Select(
            PlotGenerators.Name,
            Gen.Enum<PlotType>(),
            Gen.Enum<ReactivePlotUpdateKind>(),
            Gen.Enum<PlotXAxisKind>(),
            Gen.Long,
            Gen.Int.Nullable(),
            PlotGenerators.Value.Array[0, 3],
            Drawn.Of);

        parts.Sample(static (name, type, kind, axisKind, sequence, limit, x) =>
        {
            var key = new PlotSeriesKey(name, 1);
            var y = IndicatorModels.Positions(x.Length);
            var style = new ReactivePlotSeriesStyle();
            var update = new ReactivePlotUpdate(key, type, kind, x, y, axisKind, sequence, limit, style);
            return update.Key == key && update.PlotType == type && update.Kind == kind
                && ReferenceEquals(update.X, x) && ReferenceEquals(update.Y, y)
                && update.XAxisKind == axisKind && update.Sequence == sequence && update.MaxPoints == limit && ReferenceEquals(update.Style, style)
                && update == new ReactivePlotUpdate(key, type, kind, x, y, axisKind, sequence, limit, style)
                && update != update with { Key = new("Other", 1) }
                && update != update with { Sequence = unchecked(sequence + 1) }
                && update != update with { MaxPoints = limit is null ? 1 : null }
                && update != update with { Style = null }
                && update != update with { X = [.. x] }
                && update != update with { Y = [.. y] };
        });

        var plain = new ReactivePlotUpdate(default, PlotType.Line, ReactivePlotUpdateKind.Clear, [], [], PlotXAxisKind.Ticks, 0);
        await Assert.That(plain.MaxPoints).IsNull();
        await Assert.That(plain.Style).IsNull();
    }
}
