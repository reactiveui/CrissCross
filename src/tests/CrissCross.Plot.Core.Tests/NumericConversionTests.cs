// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks dates with an offset convert at their clock time.</summary>
public sealed partial class NumericConversionTests
{
    /// <summary>The year of the sample date.</summary>
    private const int Year = 2024;

    /// <summary>The offset of the sample date, in hours.</summary>
    private const int Offset = 5;

    /// <summary>Checks a date held as an object, or asked for by type, ignores its offset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DatesWithAnOffset_ConvertAtTheirClockTime()
    {
        DateTimeOffset date = new(Year, 1, 1, 0, 0, 0, TimeSpan.FromHours(Offset));
        object boxed = date;
        var number = date.DateTime.ToOADate();
        NumericConversion.DoubleToGeneric(number, out DateTimeOffset back);
        NumericConversion.DoubleToGeneric(number, out string text);

        await Assert.That(NumericConversion.GenericToDouble(ref boxed)).IsEqualTo(number);
        await Assert.That(back.DateTime).IsEqualTo(date.DateTime);
        await Assert.That(back.Offset).IsEqualTo(TimeSpan.Zero);
        await Assert.That(text).IsNotEmpty();
    }
}
