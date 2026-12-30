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

/// <summary>Checks <c>BoolToInvertedBoolConverter</c>.</summary>
public sealed class BoolToInvertedBoolConverterTests
{
    /// <summary>The one value used by numeric converter tests.</summary>
    private const double One = 1D;

    /// <summary>The standard progress input.</summary>
    private const double ProgressInput = 80D;

    /// <summary>The expected progress thickness.</summary>
    private const double ExpectedProgressThickness = 10D;

    /// <summary>The fallback progress thickness.</summary>
    private const double FallbackProgressThickness = 12D;

    /// <summary>The divisor used for divided-size conversion.</summary>
    private const double SizeDivisor = 4D;

    /// <summary>The expected divided-size conversion result.</summary>
    private const double ExpectedDividedSize = 20D;

    /// <summary>The standard invalid converter input.</summary>
    private const string InvalidValue = "invalid";

    /// <summary>Verifies boolean, text, progress, and divided-size converters across both variants.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ScalarConverters_ProjectExpectedValuesAndFallbacks()
    {
        IValueConverter[] inverted =
        [
            new StandardConverters.BoolToInvertedBoolConverter(),
        ];
        IValueConverter[] text =
        [
            new StandardConverters.TextToAsteriskConverter(),
        ];
        IValueConverter[] progress =
        [
            new StandardConverters.ProgressThicknessConverter(),
        ];
        IValueConverter[] divided =
        [
            new StandardConverters.DividedSizeConverter(),
        ];

        foreach (var converter in inverted)
        {
            await Assert.That(RequireBoolean(converter.Convert(true, typeof(bool), null!, CultureInfo.InvariantCulture))).IsFalse();
            await Assert.That(RequireBoolean(converter.Convert(false, typeof(bool), null!, CultureInfo.InvariantCulture))).IsTrue();
            await Assert.That(RequireBoolean(converter.Convert(InvalidValue, typeof(bool), null!, CultureInfo.InvariantCulture))).IsFalse();
            await Assert.That(converter.ConvertBack(true, typeof(bool), null!, CultureInfo.InvariantCulture)).IsEqualTo(Binding.DoNothing);
        }

        foreach (var converter in text)
        {
            await Assert.That(converter.Convert("secret", typeof(string), null!, CultureInfo.InvariantCulture)).IsEqualTo("******");
            await Assert.That(converter.Convert(null!, typeof(string), null!, CultureInfo.InvariantCulture)).IsEqualTo(string.Empty);
            await Assert.That(converter.ConvertBack("ignored", typeof(string), null!, CultureInfo.InvariantCulture)).IsEqualTo(Binding.DoNothing);
        }

        foreach (var converter in progress)
        {
            await Assert.That(converter.Convert(ProgressInput, typeof(double), null!, CultureInfo.InvariantCulture)).IsEqualTo(ExpectedProgressThickness);
            await Assert.That(converter.Convert(InvalidValue, typeof(double), null!, CultureInfo.InvariantCulture)).IsEqualTo(FallbackProgressThickness);
            await Assert.That(converter.ConvertBack(One, typeof(double), null!, CultureInfo.InvariantCulture)).IsEqualTo(Binding.DoNothing);
        }

        foreach (var converter in divided)
        {
            await Assert.That(converter.Convert(ProgressInput, typeof(double), SizeDivisor, CultureInfo.InvariantCulture)).IsEqualTo(ExpectedDividedSize);
            await Assert.That(converter.ConvertBack(One, typeof(double), null!, CultureInfo.InvariantCulture)).IsEqualTo(Binding.DoNothing);
        }
    }

    /// <summary>Returns a converter result as a required boolean value.</summary>
    /// <param name="value">The converter result.</param>
    /// <returns>The boolean result.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <c>value as bool?</c> is <see langword="null"/>.</exception>
    private static bool RequireBoolean(object? value) => value as bool? ?? throw new InvalidOperationException();
}
