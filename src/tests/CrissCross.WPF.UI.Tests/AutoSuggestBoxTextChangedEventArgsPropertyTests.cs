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

/// <summary>Properties of <see cref="AutoSuggestBoxTextChangedEventArgs"/>.</summary>
public sealed class AutoSuggestBoxTextChangedEventArgsPropertyTests
{
    /// <summary>The text and the reason are reported as they were given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextAndReason_AreWhatItWasGiven() =>
        await Assert.That(static () => Gen.Select(Gen.String, Gen.Enum<AutoSuggestionBoxTextChangeReason>(), Drawn.Of).Sample(static (text, reason) =>
        {
            AutoSuggestBoxTextChangedEventArgs args = new(UIElement.LostFocusEvent, new()) { Text = text, Reason = reason };
            return args.Text == text && args.Reason == reason;
        })).ThrowsNothing();
}
