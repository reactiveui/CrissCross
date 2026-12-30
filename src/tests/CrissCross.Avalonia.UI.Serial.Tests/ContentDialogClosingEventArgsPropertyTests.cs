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

/// <summary>Tests for <c>ContentDialogClosingEventArgs</c>.</summary>
public sealed class ContentDialogClosingEventArgsPropertyTests
{
    /// <summary>Checks the data keeps the result and whether closing is cancelled.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ResultAndCancel_AreKept() =>
        await Assert.That(static () => Gen.Select(Gen.Enum<ContentDialogResult>(), Gen.Bool, Drawn.Of).Sample(
            static (result, cancel) =>
            {
                ContentDialogClosingEventArgs args = new(result) { Cancel = cancel };
                return args.Result == result && args.Cancel == cancel;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
