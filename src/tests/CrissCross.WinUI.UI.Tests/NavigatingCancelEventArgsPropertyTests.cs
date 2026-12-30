// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using NavigatingCancelEventArgs = CrissCross.Reactive.WinUI.UI.Controls.NavigatingCancelEventArgs;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using NavigatingCancelEventArgs = CrissCross.WinUI.UI.Controls.NavigatingCancelEventArgs;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>NavigatingCancelEventArgs</c>.</summary>
public sealed class NavigatingCancelEventArgsPropertyTests
{
    /// <summary>A navigation goes ahead until a handler cancels it, and keeps its page.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CancelAndPage_KeepWhatTheHandlersDecide() =>
        await Assert.That(static () => Gen.Select(Gen.String, Gen.Bool, Drawn.Of).Sample(
                static input =>
                {
                    var (page, cancel) = input;
                    var args = new NavigatingCancelEventArgs { Page = page };
                    var started = !args.Cancel;
                    args.Cancel = cancel;
                    return started && args.Cancel == cancel && ReferenceEquals(args.Page, page);
                },
                iter: 10,
                threads: 1)).ThrowsNothing();
}
