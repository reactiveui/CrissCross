// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Converters;
#else
using CrissCross.WPF.UI.Converters;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks typed numbers are read and kept within the range.</summary>
public sealed class RangeConstrainedDoubleToDoubleConverterPropertyTests
{
    /// <summary>Verifies a typed number is clamped to the range, with either decimal separator.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConvertBack_ClampsTheTypedNumber()
    {
        Gen.Select(Gen.Double[-1e6, 1e6], Gen.Double[-1e6, 1e6], Gen.Double[-1e6, 1e6], Gen.Bool, Drawn.Of).Sample(static (value, first, second, comma) =>
        {
            var converter = new RangeConstrainedDoubleToDoubleConverter { Min = Math.Min(first, second), Max = Math.Max(first, second) };
            var text = value.ToString("R", CultureInfo.InvariantCulture);
            var result = converter.ConvertBack(comma ? text.Replace('.', ',') : text, typeof(double), null!, CultureInfo.InvariantCulture);
            return DoubleComparison.AreClose((double)result, Math.Clamp(value, converter.Min, converter.Max));
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies any text gives a number in the range or nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConvertBack_WithAnyText_StaysInTheRange()
    {
        Gen.OneOf(Gen.String, Gen.Const("NaN"), Gen.Const("Infinity"), Gen.Const("-Infinity")).Sample(static text =>
        {
            var converter = new RangeConstrainedDoubleToDoubleConverter();
            var result = converter.ConvertBack(text, typeof(double), null!, CultureInfo.InvariantCulture);
            return result == DependencyProperty.UnsetValue || (result is double number && number >= converter.Min && number <= converter.Max);
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies the source value is shown unchanged.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_ReturnsTheValue()
    {
        Gen.Double[-1e6, 1e6].Sample(static value =>
            DoubleComparison.AreClose((double)new RangeConstrainedDoubleToDoubleConverter().Convert(value, typeof(double), null!, CultureInfo.InvariantCulture), value));

        await Task.CompletedTask;
    }
}
