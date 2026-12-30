// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.Gauges.Converters;
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls.Gauges.Converters;
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what <c>RangeConstrainedDoubleToDoubleConverter</c> does.</summary>
public sealed partial class RangeConstrainedDoubleToDoubleConverterPropertyTests
{
    /// <summary>The widest number that is tried.</summary>
    private const int Largest = 100_000;

    /// <summary>A number converts as it is, and typed text is held between the limits of the converter.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constrained_HoldsTypedTextToItsLimits() =>
        await Assert.That(await UiProperty.Sample(
            static () => new RangeConstrainedDoubleToDoubleConverter(),
            Gen.Select(Gen.Int[-Largest, 0], Gen.Int[0, Largest], Gen.Int[-Largest, Largest], Drawn.Of),
            static (converter, input) =>
            {
                var (low, high, value) = input;
                converter.Min = low;
                converter.Max = high;
                var read = converter.ConvertBack(value.ToString(CultureInfo.InvariantCulture), typeof(double), null!, string.Empty);
                return Equals(read, Math.Clamp((double)value, low, high))
                    && Equals(converter.Convert((double)value, typeof(double), null!, string.Empty), (double)value)
                    && converter.ConvertBack($"x{value}", typeof(double), null!, string.Empty) == DependencyProperty.UnsetValue;
            })).IsTrue();
}
