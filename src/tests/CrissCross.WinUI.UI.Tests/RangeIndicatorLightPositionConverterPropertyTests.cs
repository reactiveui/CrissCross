// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.Gauges.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls.Gauges.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks converting back with <c>RangeIndicatorLightPositionConverter</c>.</summary>
public sealed partial class RangeIndicatorLightPositionConverterPropertyTests
{
    /// <summary>Verifies converting back returns the value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConvertBack_ReturnsTheValueItIsGiven() =>
        await Assert.That(await UiProperty.Sample(
            static () => new RangeIndicatorLightPositionConverter(),
            Gen.Select(
                Gen.OneOf(Gen.String.Select(static text => (object)text), Gen.Int.Select(static number => (object)number)),
                Gen.String,
                Gen.String,
                Drawn.Of),
            static (converter, input) =>
            {
                var (value, parameter, language) = input;
                return ReferenceEquals(converter.ConvertBack(value, typeof(object), parameter, language), value);
            })).IsTrue();
}
