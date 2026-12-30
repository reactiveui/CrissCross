// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.TickGenerators;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>The rules every time unit of a date axis keeps.</summary>
internal static class TimeUnitChecks
{
    /// <summary>The first year drawn.</summary>
    private const int FirstYear = 100;

    /// <summary>The last year drawn, leaving room to step forward.</summary>
    private const int LastYear = 9000;

    /// <summary>The most steps taken at once.</summary>
    private const int Steps = 60;

    /// <summary>The largest time zone offset in minutes.</summary>
    private const int Zone = 840;

    /// <summary>The smallest share of the least size a step can be.</summary>
    private const double Shortest = 0.9;

    /// <summary>The largest share of the least size a step from the start of a unit can be.</summary>
    private const double Longest = 1.25;

    /// <summary>Gets a moment, in any zone, and a number of steps.</summary>
    internal static Gen<Moment> Moments => Gen.Select(
        Gen.Long[new DateTime(FirstYear, 1, 1, 0, 0, 0, DateTimeKind.Unspecified).Ticks, new DateTime(LastYear, 1, 1, 0, 0, 0, DateTimeKind.Unspecified).Ticks],
        Gen.Int[-Zone, Zone],
        Gen.Int[0, Steps],
        static (ticks, minutes, steps) => new Moment(new DateTimeOffset(ticks, TimeSpan.FromMinutes(minutes)), steps));

    /// <summary>Checks a unit steps and snaps as the model does, and describes itself consistently.</summary>
    /// <param name="unit">The unit.</param>
    /// <param name="step">The model of stepping forward.</param>
    /// <param name="start">The model of the start of the unit a moment is in.</param>
    /// <param name="moment">The moment and number of steps.</param>
    /// <returns>Whether the unit agrees.</returns>
    internal static bool MatchesModel(ITimeUnit unit, Func<DateTimeOffset, int, DateTimeOffset> step, Func<DateTimeOffset, DateTimeOffset> start, in Moment moment)
    {
        var snapped = unit.Snap(moment.When);
        var next = unit.Next(moment.When, moment.Steps);
        var divisors = unit.Divisors;
        var rising = divisors[0] == 1;
        for (var i = 1; i < divisors.Count; i++)
        {
            rising &= divisors[i] > divisors[i - 1];
        }

        var one = unit.Next(snapped, 1) - snapped;
        return rising
            && snapped == start(moment.When)
            && snapped.Offset == moment.When.Offset
            && unit.Snap(snapped) == snapped
            && next == step(moment.When, moment.Steps)
            && one >= unit.MinSize * Shortest
            && one <= unit.MinSize * Longest
            && DateLabels.Format(snapped, unit.GetDateTimeFormatString()).Length > 0;
    }

    /// <summary>Gets the moment at the last whole number of a length of time.</summary>
    /// <param name="when">The moment.</param>
    /// <param name="length">The length of time.</param>
    /// <returns>The moment, with what is left over taken off.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static DateTimeOffset Truncate(DateTimeOffset when, TimeSpan length) => when.AddTicks(-(when.Ticks % length.Ticks));

    /// <summary>A moment and a number of steps from it.</summary>
    /// <param name="When">The moment.</param>
    /// <param name="Steps">The number of steps.</param>
    internal readonly record struct Moment(DateTimeOffset When, int Steps)
    {
        /// <summary>Describes the moment the same way under every culture, for the report of a failed property.</summary>
        /// <returns>The description.</returns>
        public override string ToString() => string.Create(System.Globalization.CultureInfo.InvariantCulture, $"Moment {{ When = {When:O}, Steps = {Steps} }}");
    }
}
