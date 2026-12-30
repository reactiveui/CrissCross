// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <c>ContentDialogButtonEnumToBoolConverter</c>.</summary>
public sealed class ContentDialogButtonEnumToBoolConverterPropertyTests
{
    /// <summary>The result says whether the value is the button asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_TellsWhetherTheButtonMatches() =>
        await Assert.That((PropertyCheck.Holds(
                Gen.Select(
                    Gen.Enum<ContentDialogButton>(),
                    Gen.Enum<ContentDialogButton>(),
                    static (value, wanted) => new ValueAndWantedButton(value, wanted)),
                static input => (bool)new ContentDialogButtonEnumToBoolConverter().Convert(
                    input.Value,
                    typeof(bool),
                    input.Wanted,
                    string.Empty) == (input.Value == input.Wanted)) > 0)).IsTrue();

    /// <summary>The converter never converts back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConvertBack_LeavesTheSourceAlone() =>
        await Assert.That((PropertyCheck.Holds(
                Gen.Bool,
                static value => ReferenceEquals(
                    new ContentDialogButtonEnumToBoolConverter().ConvertBack(value, typeof(ContentDialogButton), nameof(ContentDialogButton.Primary), string.Empty),
                    DependencyProperty.UnsetValue)) > 0)).IsTrue();

    /// <summary>A value and the button that is asked for.</summary>
    /// <param name="Value">The value.</param>
    /// <param name="Wanted">The button.</param>
    private readonly record struct ValueAndWantedButton(ContentDialogButton Value, ContentDialogButton Wanted);
}
