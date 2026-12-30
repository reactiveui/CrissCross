// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CsCheck;

namespace CrissCross.Plot.Tests;

/// <summary>Properties of <see cref="DateInteropExtensions"/>.</summary>
public sealed partial class DateInteropExtensionsPropertyTests
{
    /// <summary>The first year the axis can show.</summary>
    private const int FirstPlottedYear = 100;

    /// <summary>The number of kinds a date can have.</summary>
    private const int Kinds = 3;

    /// <summary>Any clock time of any kind.</summary>
    private static readonly Gen<DateTime> _values =
        Gen.Select(Gen.Long[0, DateTime.MaxValue.Ticks], Gen.Int[0, Kinds - 1], static (ticks, kind) => new DateTime(ticks, (DateTimeKind)kind));

    /// <summary>Checks a round trip gives back the clock time, and the axis position is the one a clock time had.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RoundTrip_KeepsClockTimeAndPosition()
    {
        var checks = 0;
        _values.Array.Sample(values =>
        {
            var converted = values.ToDateTimeOffsets();
            var back = converted.ToDateTimes();
            var matches = back.Length == values.Length;
            for (var i = 0; matches && i < values.Length; i++)
            {
                matches = back[i].Ticks == values[i].Ticks
                    && converted[i].DateTime.Ticks == values[i].Ticks
                    && ExactComparison.AreSameValue(NumericConversion.ToNumber(converted[i]), PositionOf(values[i]))
                    && ExactComparison.AreSameValue(NumericConversion.GenericToDouble(ref values[i]), PositionOf(values[i]));
            }

            _ = Interlocked.Increment(ref checks);
            return matches;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Gets the position version 6 gave a clock time.</summary>
    /// <param name="value">The clock time.</param>
    /// <returns>The position.</returns>
    private static double PositionOf(DateTime value) =>
        value.Year < FirstPlottedYear ? new DateTime(FirstPlottedYear, 1, 1, 0, 0, 0, DateTimeKind.Unspecified).ToOADate() : value.ToOADate();
}
