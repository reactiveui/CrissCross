// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;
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

/// <summary>Properties of <see cref="AutoSuggestBoxSuggestionChosenEventArgs"/>.</summary>
public sealed class AutoSuggestBoxSuggestionChosenEventArgsPropertyTests
{
    /// <summary>The very item chosen is reported.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedItem_IsTheItemItWasGiven() =>
        await Assert.That(static () => Gen.Int.Sample(static number =>
        {
            object item = number;
            AutoSuggestBoxSuggestionChosenEventArgs args = new(UIElement.LostFocusEvent, new()) { SelectedItem = item };
            return ReferenceEquals(args.SelectedItem, item);
        })).ThrowsNothing();
}
