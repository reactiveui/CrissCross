// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using Windows.UI;
using Size = Windows.Foundation.Size;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.Gauges.Converters;
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.Gauges.Converters;
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what <c>BackgroundColorConverter</c> does.</summary>
public sealed partial class BackgroundColorConverterPropertyTests
{
    /// <summary>The place of the gradient stop that takes the given color.</summary>
    private const double ForegroundStop = 0.982D;

    /// <summary>A solid brush gives a gradient that starts at its color, and no brush one that starts clear.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Background_StartsAtTheColorOfTheBrush() =>
        await Assert.That(await UiProperty.Sample(
            static () => new BackgroundColorConverter(),
            Gen.Select(UiValues.AnyColor, Gen.Bool, Drawn.Of),
            static (converter, input) =>
            {
                var (color, isSet) = input;
                object value = isSet ? new SolidColorBrush(color) : "not a brush";
                var expected = isSet ? color : Microsoft.UI.Colors.Transparent;
                return converter.Convert(value, typeof(Brush), null!, string.Empty) is RadialGradientBrush { GradientStops: [var first, _] }
                    && first.Color.Equals(expected)
                    && first.Offset.CompareTo((float)ForegroundStop) == 0;
            })).IsTrue();

    /// <summary>A gradient brush is left as it is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Background_KeepsABrushThatIsNotSolid() =>
        await Assert.That(await UiProperty.Sample(
            static () => new BackgroundColorConverter(),
            Gen.Const(static () => new LinearGradientBrush()),
            static (converter, brush) => ReferenceEquals(converter.Convert(brush, typeof(Brush), null!, string.Empty), brush))).IsTrue();
}
