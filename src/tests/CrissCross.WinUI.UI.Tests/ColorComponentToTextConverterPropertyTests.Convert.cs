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

/// <summary>Checks what <c>ColorComponentToTextConverter</c> does.</summary>
public sealed partial class ColorComponentToTextConverterPropertyTests
{
    /// <summary>The widest number that is tried.</summary>
    private const int Largest = 100_000;

    /// <summary>The most a component can be.</summary>
    private const double Channel = 255D;

    /// <summary>A component is written with the format of the converter, and other values write nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Component_IsWrittenWithTheFormat() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ColorComponentToTextConverter(),
            Gen.Select(Gen.Int[0, (int)Channel], Gen.OneOf("F0", "F2", "N1"), Drawn.Of),
            static (converter, input) =>
            {
                var (value, format) = input;
                converter.Format = format;
                return Equals(converter.Convert((double)value, typeof(string), null!, string.Empty), ((double)value).ToString(format, CultureInfo.InvariantCulture))
                    && Equals(converter.Convert(value, typeof(string), null!, string.Empty), string.Empty);
            })).IsTrue();

    /// <summary>Typed text gives a component held to its range, and text that is no number gives no value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Component_IsReadAndHeldToItsRange() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ColorComponentToTextConverter { Maximum = Channel },
            Gen.Int[-Largest, Largest],
            static (converter, value) =>
                Equals(converter.ConvertBack(value.ToString(CultureInfo.InvariantCulture), typeof(double), null!, string.Empty), Math.Clamp((double)value, 0D, Channel))
                && converter.ConvertBack($"x{value}", typeof(double), null!, string.Empty) == DependencyProperty.UnsetValue)).IsTrue();
}
