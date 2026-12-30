// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks converting back with <c>BackButtonVisibilityToVisibilityConverter</c>.</summary>
public sealed partial class BackButtonVisibilityToVisibilityConverterPropertyTests
{
    /// <summary>Verifies converting back gives no value for any input.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConvertBack_GivesNoValue() =>
        await Assert.That(await UiProperty.Sample(
            static () => new BackButtonVisibilityToVisibilityConverter(),
            Gen.Select(
                Gen.OneOf(Gen.String.Select(static text => (object)text), Gen.Int.Select(static number => (object)number)),
                Gen.String,
                Gen.String,
                Drawn.Of),
            static (converter, input) =>
            {
                var (value, parameter, language) = input;
                return converter.ConvertBack(value, typeof(object), parameter, language) == DependencyProperty.UnsetValue;
            })).IsTrue();
}
