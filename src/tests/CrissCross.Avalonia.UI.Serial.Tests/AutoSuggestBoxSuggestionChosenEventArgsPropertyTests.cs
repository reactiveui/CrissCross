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

/// <summary>Properties of <see cref="AutoSuggestBoxSuggestionChosenEventArgs"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class AutoSuggestBoxSuggestionChosenEventArgsPropertyTests
{
    /// <summary>Checks the chosen item is kept, and there is always one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedItem_IsKept()
    {
        var routed = global::Avalonia.Controls.Button.ClickEvent;
        Gen.String.Sample(
            text => ReferenceEquals(new AutoSuggestBoxSuggestionChosenEventArgs(routed, this) { SelectedItem = text }.SelectedItem, text),
            threads: 1);

        await Assert.That(new AutoSuggestBoxSuggestionChosenEventArgs(routed, this).SelectedItem).IsNotNull();
    }
}
