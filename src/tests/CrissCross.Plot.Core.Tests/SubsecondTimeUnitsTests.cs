// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Plot.TickGenerators.TimeUnits;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the format of times with parts of a second.</summary>
public sealed class SubsecondTimeUnitsTests
{
    /// <summary>The format has the date on one line and a time with the fraction on the next.</summary>
    /// <param name="fraction">The fraction format.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    [Arguments("f")]
    [Arguments("ff")]
    [Arguments("fff")]
    public async Task SubsecondFormat_ShowsTheFraction(string fraction)
    {
        var format = CultureInfo.CurrentCulture.DateTimeFormat;
        var hour = format.LongTimePattern.Contains('H', StringComparison.Ordinal) ? "HH" : "hh";

        await Assert.That(SubsecondTimeUnits.GetFormatString(fraction)).IsEqualTo($"{format.ShortDatePattern}\n{hour}:mm:ss.{fraction}");
    }
}
