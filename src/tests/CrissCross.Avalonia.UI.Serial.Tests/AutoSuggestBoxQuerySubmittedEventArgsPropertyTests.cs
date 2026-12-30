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

/// <summary>Properties of <see cref="AutoSuggestBoxQuerySubmittedEventArgs"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class AutoSuggestBoxQuerySubmittedEventArgsPropertyTests
{
    /// <summary>Checks the query is kept, and is empty until it is set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task QueryText_IsKept()
    {
        var routed = global::Avalonia.Controls.Button.ClickEvent;
        Gen.String.Sample(
            text => new AutoSuggestBoxQuerySubmittedEventArgs(routed, this) { QueryText = text }.QueryText == text,
            threads: 1);

        await Assert.That(new AutoSuggestBoxQuerySubmittedEventArgs(routed, this).QueryText).IsEmpty();
    }
}
