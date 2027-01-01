// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Property tests for <see cref="AxisDates"/>.</summary>
public sealed class AxisDatesPropertyTests
{
    /// <summary>The format the positions are shown in.</summary>
    private const string TimeFormat = "T";

    /// <summary>A position well below the first date .NET can convert.</summary>
    private const double BelowEveryDate = -700_000;

    /// <summary>A position well above the last date .NET can convert.</summary>
    private const double AboveEveryDate = 3_000_000;

    /// <summary>Positions on both sides of each end of the dates, and any number at all.</summary>
    private static readonly Gen<double> Positions = Gen.OneOf(Gen.Double[BelowEveryDate, AboveEveryDate], Gen.Double);

    /// <summary>Checks any position counts as a date exactly when .NET can convert it, and is shown as that date or else as a plain number.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures(OtherCalendars = true)]
    public async Task IsSupportedAndToText_AgreeWithTheDatesTheRuntimeConverts()
    {
        static void Check() => Positions.Sample(static position =>
        {
            string expected;
            bool converts;
            try
            {
                expected = DateLabels.Format(new(DateTime.FromOADate(position), TimeSpan.Zero), TimeFormat);
                converts = true;
            }
            catch (ArgumentException)
            {
                expected = position.ToString("F2", CultureInfo.CurrentCulture);
                converts = false;
            }

            return AxisDates.IsSupported(position) == converts && AxisDates.ToText(position, TimeFormat) == expected;
        });

        await Assert.That(Check).ThrowsNothing();
    }
}
