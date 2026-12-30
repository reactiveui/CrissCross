// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Takes both sides of the choices in <c>AutoSuggestBox</c>.</summary>
public sealed partial class AutoSuggestBoxPropertyTests
{
    /// <summary>An absent suggestion has no text, so the built-in filter drops it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Filtering_DropsAnAbsentSuggestion()
    {
        Typed box = new() { OriginalItemsSource = new object?[] { "alpha", null } };
        box.Type("al");
        await Assert.That(box.ItemsSource is System.Collections.ICollection { Count: 1 }).IsTrue();
    }

    /// <summary>A box the test can type into.</summary>
    private sealed class Typed : AutoSuggestBox
    {
        /// <summary>Raises the change a user's typing raises.</summary>
        /// <param name="text">The text typed.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Type(string text) => OnTextChanged(AutoSuggestionBoxTextChangeReason.UserInput, text);
    }
}
