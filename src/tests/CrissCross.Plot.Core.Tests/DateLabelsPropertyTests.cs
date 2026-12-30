// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <see cref="DateLabels"/>.</summary>
public sealed class DateLabelsPropertyTests
{
    /// <summary>Every date there is.</summary>
    private static readonly Gen<long> Ticks = Gen.Long[DateTime.MinValue.Ticks, DateTime.MaxValue.Ticks];

    /// <summary>Every date gets a label: in the calendar of the culture when it holds the date, else the Gregorian one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task Format_LabelsEveryDate()
    {
        var checks = PropertyCheck.Holds(Ticks, static ticks =>
        {
            DateTimeOffset date = new(ticks, TimeSpan.Zero);
            var culture = CultureInfo.CurrentCulture;
            var calendar = culture.DateTimeFormat.Calendar;
            var label = DateLabels.Format(date, "d MMMM yyyy");
            var held = date.DateTime >= calendar.MinSupportedDateTime && date.DateTime <= calendar.MaxSupportedDateTime;
            return held ? label == date.ToString("d MMMM yyyy", culture) : label.Length > 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
