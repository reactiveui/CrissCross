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

/// <summary>Checks what <c>AutoSuggestBoxQuerySubmittedEventArgs</c> does.</summary>
public sealed class AutoSuggestBoxQuerySubmittedEventArgsPropertyTests
{
    /// <summary>The submitted text and the handled flag keep what they are given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Query_KeepsItsValues() =>
        await Assert.That(static () =>
            Gen.Select(Gen.String, Gen.Bool, Drawn.Of).Sample(static (text, handled) =>
            {
                var made = new AutoSuggestBoxQuerySubmittedEventArgs { QueryText = text, Handled = handled };
                return made.QueryText == text && made.Handled == handled;
            })).ThrowsNothing();
}
