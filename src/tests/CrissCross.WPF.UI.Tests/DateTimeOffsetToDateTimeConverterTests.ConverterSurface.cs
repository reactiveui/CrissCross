// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using Binding = System.Windows.Data.Binding;
using Brush = System.Windows.Media.Brush;
using Color = System.Windows.Media.Color;
#if REACTIVELIST_REACTIVE
using StandardBackButtonVisibility = CrissCross.Reactive.WPF.UI.Controls.NavigationViewBackButtonVisible;
using StandardConverters = CrissCross.Reactive.WPF.UI.Converters;
using StandardPickerType = CrissCross.Reactive.WPF.UI.PickerType;
#else
using StandardBackButtonVisibility = CrissCross.WPF.UI.Controls.NavigationViewBackButtonVisible;
using StandardConverters = CrissCross.WPF.UI.Converters;
using StandardPickerType = CrissCross.WPF.UI.PickerType;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>DateTimeOffsetToDateTimeConverter</c>.</summary>
public sealed class DateTimeOffsetToDateTimeConverterTests
{
    /// <summary>The year used by date conversion tests.</summary>
    private const int TestYear = 2026;

    /// <summary>The month used by date conversion tests.</summary>
    private const int TestMonth = 7;

    /// <summary>The day used by date conversion tests.</summary>
    private const int TestDay = 26;

    /// <summary>The hour used by date conversion tests.</summary>
    private const int TestHour = 12;

    /// <summary>The zero integer used by integer converter tests.</summary>
    private const int IntegerZero = 0;

    /// <summary>The standard invalid converter input.</summary>
    private const string InvalidValue = "invalid";

    /// <summary>Verifies date and enum converters preserve values and reject mismatched enum inputs.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DateAndEnumConverters_EnforceTypedContracts()
    {
        IValueConverter[] dates =
        [
            new StandardConverters.DateTimeOffsetToDateTimeConverter(),
        ];
        IValueConverter[] enums =
        [
            new StandardConverters.EnumToBoolConverter<DayOfWeek>(),
        ];
        var date = new DateTimeOffset(TestYear, TestMonth, TestDay, TestHour, IntegerZero, IntegerZero, TimeSpan.Zero);

        foreach (var converter in dates)
        {
            var local = converter.Convert(date, typeof(DateTime), null, CultureInfo.InvariantCulture);
            await Assert.That(local is DateTime).IsTrue();
            await Assert.That(converter.Convert(null, typeof(DateTime), null, CultureInfo.InvariantCulture)).IsNull();
            await Assert.That(converter.Convert(InvalidValue, typeof(DateTime), null, CultureInfo.InvariantCulture)).IsEqualTo(Binding.DoNothing);
            await Assert.That(converter.ConvertBack(local, typeof(DateTimeOffset), null, CultureInfo.InvariantCulture) is DateTimeOffset).IsTrue();
            await Assert.That(converter.ConvertBack(null, typeof(DateTimeOffset), null, CultureInfo.InvariantCulture)).IsNull();
            await Assert.That(converter.ConvertBack(InvalidValue, typeof(DateTimeOffset), null, CultureInfo.InvariantCulture)).IsEqualTo(Binding.DoNothing);
        }

        foreach (var converter in enums)
        {
            await Assert.That(RequireBoolean(converter.Convert(DayOfWeek.Sunday, typeof(bool), DayOfWeek.Sunday, CultureInfo.InvariantCulture))).IsTrue();
            await Assert.That(RequireBoolean(converter.Convert(DayOfWeek.Monday, typeof(bool), DayOfWeek.Sunday, CultureInfo.InvariantCulture))).IsFalse();
            await Assert.That(() => converter.Convert(InvalidValue, typeof(bool), DayOfWeek.Sunday, CultureInfo.InvariantCulture)).Throws<ArgumentException>();
            await Assert.That(() => converter.Convert(DayOfWeek.Sunday, typeof(bool), InvalidValue, CultureInfo.InvariantCulture)).Throws<ArgumentException>();
            await Assert.That(converter.ConvertBack(true, typeof(DayOfWeek), DayOfWeek.Sunday, CultureInfo.InvariantCulture)).IsEqualTo(Binding.DoNothing);
        }
    }

    /// <summary>Returns a converter result as a required boolean value.</summary>
    /// <param name="value">The converter result.</param>
    /// <returns>The boolean result.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <c>value as bool?</c> is <see langword="null"/>.</exception>
    private static bool RequireBoolean(object? value) => value as bool? ?? throw new InvalidOperationException();
}
