// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what <c>AutoSuggestBoxTextChangedEventArgs</c> does.</summary>
public sealed class AutoSuggestBoxTextChangedEventArgsPropertyTests
{
    /// <summary>The changed text, the reason and the handled flag keep what they are given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Change_KeepsItsValues() =>
        await Assert.That(static () =>
            Gen.Select(Gen.String, Gen.Enum<AutoSuggestionBoxTextChangeReason>(), Gen.Bool, Drawn.Of).Sample(static (text, reason, handled) =>
            {
                var made = new AutoSuggestBoxTextChangedEventArgs { Text = text, Reason = reason, Handled = handled };
                return made.Text == text && made.Reason == reason && made.Handled == handled;
            })).ThrowsNothing();
}
