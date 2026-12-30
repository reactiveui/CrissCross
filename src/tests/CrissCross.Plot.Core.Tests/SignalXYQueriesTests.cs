// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Plot.DataSources;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests <see cref="SignalXYQueries"/>.</summary>
public class SignalXYQueriesTests
{
    /// <summary>The first X value.</summary>
    private const double FirstX = 1;

    /// <summary>The second X value.</summary>
    private const double SecondX = 2;

    /// <summary>The first Y value.</summary>
    private const double FirstY = 3;

    /// <summary>The second Y value.</summary>
    private const double SecondY = 4;

    /// <summary>A scale that doubles.</summary>
    private const double Doubled = 2;

    /// <summary>Two points to read.</summary>
    private static readonly DoubleArrayPoints _points = new([FirstX, SecondX], [FirstY, SecondY]);

    /// <summary>Checks lists of different lengths are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ThrowIfUnpaired_RefusesDifferentCounts()
    {
        await Assert.That(static () => SignalXYQueries.ThrowIfUnpaired(0, 1)).Throws<ArgumentException>();
        await Assert.That(static () => SignalXYQueries.ThrowIfUnpaired(1, 1)).ThrowsNothing();
    }

    /// <summary>Checks the last index asked for never passes the last point.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Shown_StopsAtTheLastPoint()
    {
        var shown = SignalXYQueries.Shown(SignalXYView.Unchanged, _points.Count);

        await Assert.That(Drawn.Of(shown.Min, shown.Max)).IsEqualTo(Drawn.Of(0, 1));
    }

    /// <summary>Checks a rotated view swaps which value runs across.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Values_SwapWhenRotated()
    {
        var view = SignalXYView.Unchanged with { Rotated = true, XScale = Doubled };
        Coordinates stored = new(SecondX, SecondY);
        Coordinates scaled = new(SecondX * Doubled, SecondY);

        using (Assert.Multiple())
        {
            await Assert.That(SignalXYQueries.AcrossValue(_points, view, 0)).IsEqualTo(FirstY);
            await Assert.That(SignalXYQueries.UpValue(_points, view, 0)).IsEqualTo(FirstX);
            await Assert.That(SignalXYQueries.AcrossValueScaled(_points, view, 0)).IsEqualTo(FirstY);
            await Assert.That(SignalXYQueries.UpValueScaled(_points, view, 0)).IsEqualTo(FirstX * Doubled);
            await Assert.That(SignalXYQueries.Coordinate(_points, 1)).IsEqualTo(stored);
            await Assert.That(SignalXYQueries.ScaledCoordinate(_points, view, 1)).IsEqualTo(scaled);
        }
    }

    /// <summary>Checks a rotated view turns the limits of the points.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetAxisLimits_TurnsWithTheView()
    {
        var limits = SignalXYQueries.GetAxisLimits(_points, SignalXYView.Unchanged with { Rotated = true });
        AxisLimits expected = new(FirstY, SecondY, FirstX, SecondX);

        await Assert.That(limits).IsEqualTo(expected);
    }
}
