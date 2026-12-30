// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="AutoSuggestBoxTextChangedEventArgs"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class AutoSuggestBoxTextChangedEventArgsPropertyTests
{
    /// <summary>Checks the text and the reason are kept, and the text is empty until it is set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextAndReason_AreKept()
    {
        var routed = global::Avalonia.Controls.Button.ClickEvent;
        Gen.Select(Gen.String, Gen.OneOf(Enum.GetValues<AutoSuggestionBoxTextChangeReason>()), Drawn.Of).Sample(
            (text, reason) =>
            {
                var typed = new AutoSuggestBoxTextChangedEventArgs(routed, this) { Text = text, Reason = reason };
                return typed.Text == text && typed.Reason == reason;
            },
            threads: 1);

        await Assert.That(new AutoSuggestBoxTextChangedEventArgs(routed, this).Text).IsEmpty();
    }
}
