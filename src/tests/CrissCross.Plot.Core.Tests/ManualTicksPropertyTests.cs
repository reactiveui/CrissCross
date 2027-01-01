// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the picking of manual ticks.</summary>
public sealed class ManualTicksPropertyTests
{
    /// <summary>The ticks that were given and the range looked at.</summary>
    private static readonly Gen<Drawn<List<int>, int, int>> _manual =
        Gen.Select(Gen.Int[-10, 10].List[0, 8], Gen.Int[-10, 10], Gen.Int[-10, 10], Drawn.Of);

    /// <summary>The picked ticks are those inside the range, in the order added, whatever was picked before.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PickInside_FiltersInOrder() =>
        await Assert.That(PropertyCheck.Holds(_manual, static input =>
        {
            var (numbers, low, high) = input;
            var ticks = numbers.ConvertAll(static n => Tick.Major(n, "t"));
            CoordinateRange range = new(low, high);
            var expected = ticks.FindAll(t => range.Contains(t.Position));
            var before = ManualTicks.PickInside(ticks, new(high, low + high), PickedTicks.None);
            var actual = ManualTicks.PickInside(ticks, range, before).Ticks;
            if (actual.Length != expected.Count || !ReferenceEquals(ManualTicks.PickInside([.. ticks], range, new(actual)).Ticks, actual))
            {
                return false;
            }

            for (var i = 0; i < actual.Length; i++)
            {
                if (!actual[i].Equals(expected[i]))
                {
                    return false;
                }
            }

            return true;
        })).IsGreaterThan(0);

    /// <summary>Checks ticks set by hand show only while in view, in the order added.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ManualTicks_ShowWhileInView()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, TickCases.Most].Array[0, TickCases.Most], Gen.Int[0, TickCases.Most], Gen.Int[0, TickCases.Most], Drawn.Of), static input =>
        {
            var (places, low, span) = input;
            var positions = new double[places.Length];
            var labels = new string[places.Length];
            NumericManual minor = new();
            for (var index = 0; index < places.Length; index++)
            {
                positions[index] = places[index];
                labels[index] = $"tick {index}";
                minor.AddMinor(places[index]);
            }

            NumericManual major = new(positions, labels);
            Tick[] made = [.. Array.ConvertAll(positions, static position => Tick.Major(position, "made"))];
            NumericManual given = new(made);
            CoordinateRange view = new(low, low + span);
            using var paint = Paint.NewDisposablePaint();
            major.Regenerate(view, Edge.Bottom, new((float)TickCases.Large), paint, new());
            minor.Regenerate(view, Edge.Bottom, new((float)TickCases.Large), paint, new());
            given.Regenerate(view, Edge.Bottom, new((float)TickCases.Large), paint, new());
            List<Tick> expectedMajor = [];
            List<Tick> expectedMinor = [];
            List<Tick> expectedGiven = [];
            for (var index = 0; index < places.Length; index++)
            {
                if (places[index] < low || places[index] > low + span)
                {
                    continue;
                }

                expectedMajor.Add(Tick.Major(places[index], labels[index]));
                expectedMinor.Add(Tick.Minor(places[index]));
                expectedGiven.Add(made[index]);
            }

            double[] one = [1];
            string[] none = [];
            var mismatched = false;
            try
            {
                _ = new NumericManual(one, none);
            }
            catch (ArgumentException)
            {
                mismatched = true;
            }

            return mismatched && major.Ticks.AsSpan().SequenceEqual(expectedMajor.ToArray()) && minor.Ticks.AsSpan().SequenceEqual(expectedMinor.ToArray())
                && given.Ticks.AsSpan().SequenceEqual(expectedGiven.ToArray());
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
