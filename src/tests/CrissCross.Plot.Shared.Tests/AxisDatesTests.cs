// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks how positions on a time axis are shown as text.</summary>
public sealed partial class AxisDatesTests
{
    /// <summary>Checks a position is a date exactly when .NET can convert it.</summary>
    /// <param name="position">The position.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    [Arguments(0)]
    [Arguments(46_000.5)]
    [Arguments(-657_434)]
    [Arguments(-657_435)]
    [Arguments(-657_435.5)]
    [Arguments(2_958_465.9)]
    [Arguments(2_958_465.999_999_988)]
    [Arguments(2_958_465.999_999_995)]
    [Arguments(2_958_466)]
    [Arguments(double.MaxValue)]
    [Arguments(double.NaN)]
    [Arguments(double.NegativeInfinity)]
    public async Task Position_IsADateWhenItConverts(double position)
    {
        string expected;
        try
        {
            expected = DateLabels.Format(new(DateTime.FromOADate(position), TimeSpan.Zero), TimeFormat);
        }
        catch (ArgumentException)
        {
            expected = position.ToString("F2", CultureInfo.CurrentCulture);
        }

        await Assert.That(AxisDates.ToText(position, TimeFormat)).IsEqualTo(expected);
    }
}
