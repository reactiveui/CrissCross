// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>IColormapExtensions</c>.</summary>
public sealed class IColormapExtensionsPropertyTests
{
    /// <summary>Checks each item takes the color at its share of the way between two fractions.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetColor_SpreadsItemsBetweenTheFractions()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Count, Count, Gen.Int[0, Four], Gen.Int[0, Four], static (a, b, c, d) => new ShareCase(a, b + Two, c / Quarters, d / Quarters)), static input =>
        {
            var index = input.Index % input.Count;
            var share = (((double)index / (input.Count - 1)) * (input.End - input.Start)) + input.Start;
            var toEnd = (((double)index / (input.Count - 1)) * (1 - input.Start)) + input.Start;
            return Ramp.GetColor(index, input.Count, input.Start, input.End) == RampAt(share)
                && Ramp.GetColor(index, input.Count, input.Start) == RampAt(toEnd)
                && Ramp.GetColor(index, input.Count) == RampAt((double)index / (input.Count - 1))
                && Ramp.GetColor(0, 1, input.Start, input.End) == RampAt(OneHalf)
                && Ramp.GetColor(double.NaN, new(0, 1)).Alpha == 0
                && Ramp.GetColor(input.Start, new(input.End, input.End)) == RampAt(0)
                && Ramp.GetColor(input.Start * Two, new(0, Two)) == RampAt(input.Start);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a list of colors steps evenly between clamped fractions, and unreal fractions are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetColors_StepEvenlyBetweenTheFractions()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Count, Gen.Int[-Two, Six], Gen.Int[-Two, Six], static (a, b, c) => new ShareCase(0, a, b / Quarters, c / Quarters)), static input =>
        {
            var colors = Ramp.GetColors(input.Count, input.Start, input.End);
            var top = Math.Clamp(input.End, 0, 1);
            var bottom = Math.Clamp(input.Start, 0, top);
            var right = colors.Length == input.Count;
            for (var i = 0; right && i < colors.Length; i++)
            {
                right = colors[i] == (input.Count == 1 ? RampAt(0) : RampAt((i * ((top - bottom) / (input.Count - 1))) + bottom));
            }

            return right
                && Ramp.GetColors(input.Count).AsSpan().SequenceEqual(Ramp.GetColors(input.Count, 0, 1))
                && Ramp.GetColors(input.Count, input.Start).AsSpan().SequenceEqual(Ramp.GetColors(input.Count, input.Start, 1))
                && Refuses<ArgumentException>(static () => _ = Ramp.GetColors(Two, double.NaN, 1))
                && Refuses<ArgumentException>(static () => _ = Ramp.GetColors(Two, 0, double.PositiveInfinity));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a reversed map reads from the other end and inverted maps change each color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Reversed_AndInverted_ChangeTheColorAsNamed()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, Reach], static input =>
        {
            var position = input / Percent;
            var plain = Ramp.GetColor(position);
            return Ramp.Reversed().GetColor(position) == Ramp.GetColor(1.0 - position)
                && Ramp.Invert().GetColor(position) == plain.Inverted()
                && Ramp.InvertHue().GetColor(position) == plain.InvertedHue();
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a picture of a map runs from its start to its end, across or upwards.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetImageHorizontal_AndVertical_PaintTheRamp()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[1, Six], Gen.Int[Two, 9], static (a, b) => new ShareCase(a, b, 0, 0)), static input =>
        {
            using var across = Ramp.GetImageHorizontal(input.Index, input.Count);
            using var upwards = Ramp.GetImageVertical(input.Count, input.Index);
            using var tall = Ramp.GetImageHorizontal(input.Index);
            using var wide = Ramp.GetImageVertical(input.Count);
            using var standard = Ramp.GetImageHorizontal();
            using var standing = Ramp.GetImageVertical();
            var row = across.GetArrayRGB();
            var column = upwards.GetArrayRGB();
            var right = across.Width == input.Count && across.Height == input.Index && upwards.Height == input.Count && upwards.Width == input.Index
                && tall.Width == MapLength && tall.Height == input.Index && wide.Height == input.Count && wide.Width == 1
                && standard.Width == MapLength && standard.Height == 1 && standing.Height == MapLength && standing.Width == 1;
            for (var i = 0; right && i < input.Count; i++)
            {
                var share = (double)i / (input.Count - 1);
                right = row[0, i] == RampAt(share) && column[i, 0] == RampAt(1 - share);
            }

            return right;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>A place in a list of colors and the fractions it is drawn between.</summary>
    /// <param name="Index">The place.</param>
    /// <param name="Count">The length.</param>
    /// <param name="Start">The first fraction.</param>
    /// <param name="End">The last fraction.</param>
    private readonly record struct ShareCase(int Index, int Count, double Start, double End);
}
