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

/// <summary>Checks what <c>ContentDialogClosingEventArgs</c> does.</summary>
public sealed class ContentDialogClosingEventArgsPropertyTests
{
    /// <summary>A dialog closing keeps its result and whether it is cancelled.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Closing_KeepsItsValues() =>
        await Assert.That(static () =>
            Gen.Select(Gen.Enum<ContentDialogResult>(), Gen.Bool, Drawn.Of).Sample(static (result, cancel) =>
            {
                var made = new ContentDialogClosingEventArgs { Result = result, Cancel = cancel };
                return made.Result == result && made.Cancel == cancel;
            })).ThrowsNothing();
}
