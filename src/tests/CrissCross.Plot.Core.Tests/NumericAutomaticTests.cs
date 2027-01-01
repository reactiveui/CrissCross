// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using CrissCross.Plot.TickGenerators;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Tests of <see cref="NumericAutomatic"/>.</summary>
public sealed class NumericAutomaticTests
{
    /// <summary>The length of the axis in pixels.</summary>
    private const float AxisLength = 400;

    /// <summary>The end of the axis.</summary>
    private const double End = 10;

    /// <summary>The number of minor spaces that gives more minor ticks than are collected without an array.</summary>
    private const int ManySpaces = 1_000;

    /// <summary>Checks the two axis lengths of one drawing both keep their ticks, and a third lets go of the first.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures("en-US")]
    public async Task Regenerate_KeepsTheLastTwoAnswers()
    {
        NumericAutomatic generator = new();

        var whole = Ask(generator, AxisLength);
        var inner = Ask(generator, AxisLength - 1);
        var wholeAgain = Ask(generator, AxisLength);
        var innerAgain = Ask(generator, AxisLength - 1);
        _ = Ask(generator, AxisLength + 1);
        var wholeAfterAnother = Ask(generator, AxisLength);

        await Assert.That(wholeAgain).IsSameReferenceAs(whole);
        await Assert.That(innerAgain).IsSameReferenceAs(inner);
        await Assert.That(wholeAfterAnother).IsNotSameReferenceAs(whole);
        await Assert.That(wholeAfterAnother.AsSpan().SequenceEqual(whole)).IsTrue();
    }

    /// <summary>Checks a formatter of the caller is asked each time, because it can change its mind.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures("en-US")]
    public async Task Regenerate_CustomFormatter_IsAskedEachTime()
    {
        var unit = "m";
        NumericAutomatic generator = new() { LabelFormatter = value => value.ToString(CultureInfo.InvariantCulture) + unit };

        var before = Ask(generator, AxisLength);
        unit = "s";
        var after = Ask(generator, AxisLength);

        await Assert.That(before[0].Label).EndsWith("m");
        await Assert.That(after[0].Label).EndsWith("s");
    }

    /// <summary>Checks a minor tick generator of the caller is asked each time.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures("en-US")]
    public async Task Regenerate_CustomMinorTicks_AreAskedForEachTime()
    {
        SingleMinorTick minor = new();
        NumericAutomatic generator = new() { MinorTickGenerator = minor };

        var before = Ask(generator, AxisLength);
        minor.Position = 1 + 1;
        var after = Ask(generator, AxisLength);

        await Assert.That(before[^1]).IsEqualTo(Tick.Minor(1));
        await Assert.That(after[^1]).IsEqualTo(Tick.Minor(1 + 1));
    }

    /// <summary>Checks an axis with a great many minor ticks gets every one of them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures("en-US")]
    public async Task Regenerate_ManyMinorTicks_GivesAllOfThem()
    {
        EvenlySpacedMinorTickGenerator minor = new(ManySpaces);
        NumericAutomatic generator = new() { MinorTickGenerator = minor };

        var ticks = Ask(generator, AxisLength);
        var major = Array.ConvertAll(Array.FindAll(ticks, static tick => tick.IsMajor), static tick => tick.Position);
        double[] expected = [.. minor.GetMinorTicks(major, new(0, End))];
        var actual = Array.ConvertAll(Array.FindAll(ticks, static tick => !tick.IsMajor), static tick => tick.Position);

        await Assert.That(actual.Length).IsGreaterThan(ManySpaces);
        await Assert.That(actual.AsSpan().SequenceEqual(expected)).IsTrue();
    }

    /// <summary>Checks an upright axis with a wanted number of ticks keeps them, however high its labels are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures("en-US")]
    public async Task Regenerate_WantedTicksOnAnUprightAxis_IgnoresTheLabelHeight()
    {
        const int Wanted = 10;
        NumericAutomatic small = new() { TargetTickCount = Wanted };
        NumericAutomatic large = new() { TargetTickCount = Wanted };
        using var paint = Paint.NewDisposablePaint();

        small.Regenerate(new(0, End), Edge.Left, new(AxisLength), paint, new());
        large.Regenerate(new(0, End), Edge.Left, new(AxisLength), paint, new() { FontSize = AxisLength });

        await Assert.That(small.Ticks.Length).IsGreaterThan(1);
        await Assert.That(large.Ticks.AsSpan().SequenceEqual(small.Ticks)).IsTrue();
    }

    /// <summary>Asks for the ticks of an axis.</summary>
    /// <param name="generator">The generator.</param>
    /// <param name="length">The length of the axis in pixels.</param>
    /// <returns>The ticks.</returns>
    private static Tick[] Ask(NumericAutomatic generator, float length)
    {
        using var paint = Paint.NewDisposablePaint();
        generator.Regenerate(new(0, End), Edge.Bottom, new(length), paint, new());
        return generator.Ticks;
    }

    /// <summary>Gives one minor tick.</summary>
    private sealed class SingleMinorTick : IMinorTickGenerator
    {
        /// <summary>Gets or sets the position of the tick.</summary>
        internal double Position { get; set; } = 1;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IEnumerable<double> GetMinorTicks(double[] majorTicks, CoordinateRange visibleRange) => [Position];
    }
}
