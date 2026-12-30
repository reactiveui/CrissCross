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

/// <summary>Checks what <c>AutoSuggestBoxSuggestionChosenEventArgs</c> does.</summary>
public sealed class AutoSuggestBoxSuggestionChosenEventArgsPropertyTests
{
    /// <summary>The chosen item and the handled flag keep what they are given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Suggestion_KeepsItsValues() =>
        await Assert.That(static () =>
            Gen.Select(Gen.String, Gen.Bool, Drawn.Of).Sample(static (item, handled) =>
            {
                var made = new AutoSuggestBoxSuggestionChosenEventArgs { SelectedItem = item, Handled = handled };
                return ReferenceEquals(made.SelectedItem, item) && made.Handled == handled;
            })).ThrowsNothing();
}
