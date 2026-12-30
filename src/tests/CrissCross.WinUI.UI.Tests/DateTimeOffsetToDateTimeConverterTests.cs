// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the <see cref="DateTimeOffsetToDateTimeConverter"/>.</summary>
public sealed class DateTimeOffsetToDateTimeConverterTests
{
    /// <summary>A date keeps its instant in both directions.</summary>
    /// <param name="text">The date.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("2026-03-01T10:20:30+00:00")]
    [Arguments("2026-07-01T23:30:00+09:00")]
    [Arguments("2026-12-31T00:00:00-08:00")]
    public async Task Convert_KeepsTheInstant(string text)
    {
        var date = DateTimeOffset.Parse(text, CultureInfo.InvariantCulture);
        var converter = new DateTimeOffsetToDateTimeConverter();

        var local = converter.Convert(date, typeof(DateTime), null, string.Empty);
        var restored = converter.ConvertBack(local, typeof(DateTimeOffset), null, string.Empty);

        await Assert.That(local).IsEqualTo(date.UtcDateTime.ToLocalTime());
        await Assert.That(restored).IsEqualTo(date);
    }

    /// <summary>A date too close to the first or last supported date for its offset is read as UTC.</summary>
    /// <param name="ticks">The ticks of the date.</param>
    /// <param name="offsetHours">The offset of the zone.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0L, 10)]
    [Arguments(3_155_378_975_999_999_999L, -10)]
    public async Task ToDateTimeOffset_HandlesTheEndsOfTheCalendar(long ticks, int offsetHours)
    {
        var zone = TimeZoneInfo.CreateCustomTimeZone("test", TimeSpan.FromHours(offsetHours), "test", "test");

        DateTimeOffset expected = new(ticks, TimeSpan.Zero);

        var converted = DateTimeOffsetToDateTimeConverter.ToDateTimeOffset(new(ticks, DateTimeKind.Unspecified), zone);

        await Assert.That(converted).IsEqualTo(expected);
    }

    /// <summary>A missing date stays missing.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Convert_KeepsAMissingDate()
    {
        var converter = new DateTimeOffsetToDateTimeConverter();

        await Assert.That(converter.Convert(null, typeof(DateTime), null, string.Empty)).IsNull();
        await Assert.That(converter.ConvertBack(null, typeof(DateTimeOffset), null, string.Empty)).IsNull();
    }

    /// <summary>A converter given a value of another kind says so or passes it on.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task OtherValues_ArePassedOnOrRefused()
    {
        const string sample = "Sample";
        var dates = new DateTimeOffsetToDateTimeConverter();
        var none = $"{dates.Convert(null, typeof(object), null, string.Empty) is null} {dates.ConvertBack(null, typeof(object), null, string.Empty) is null}";
        var wrong = dates.Convert(sample, typeof(object), null, string.Empty) == DependencyProperty.UnsetValue
            && dates.ConvertBack(sample, typeof(object), null, string.Empty) == DependencyProperty.UnsetValue;
        var seen = ($"{none} {wrong}");

        await Assert.That(seen).IsEqualTo("True True True");
    }
}
