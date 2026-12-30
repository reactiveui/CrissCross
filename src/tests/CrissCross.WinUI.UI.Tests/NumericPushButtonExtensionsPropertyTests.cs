// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using ButtonText = CrissCross.Reactive.WinUI.UI.Controls.NumericPushButtonExtensions;
using NumericPushButton = CrissCross.Reactive.WinUI.UI.Controls.NumericPushButton;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ButtonText = CrissCross.WinUI.UI.Controls.NumericPushButtonExtensions;
using NumericPushButton = CrissCross.WinUI.UI.Controls.NumericPushButton;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>NumericPushButtonExtensions</c>.</summary>
public sealed class NumericPushButtonExtensionsPropertyTests
{
    /// <summary>The content is written again from the value and the units, and a missing button is left alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task UpdateSpinButtonContent_WritesTheContentOfTheValue() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Select(Gen.Int[0, 100], Gen.String[Gen.Char['a', 'z'], 0, 3], Drawn.Of),
            static (_, input) =>
            {
                var (value, units) = input;
                using var button = new NumericPushButton { Value = value, Units = units };
                button.Content = null;
                var same = ReferenceEquals(ButtonText.UpdateSpinButtonContent(button), button);
                return same && Equals($"{button.Content}", $"{NumericPushButton.FormatContent(button.Value, button.DecimalPlaces, button.Units, button.UnitsOnNewLine)}")
                    && ButtonText.UpdateSpinButtonContent(null) is null;
            })).IsTrue();
}
