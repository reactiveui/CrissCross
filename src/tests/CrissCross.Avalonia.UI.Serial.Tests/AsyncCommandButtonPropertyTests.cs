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

/// <summary>Property tests for <see cref="AsyncCommandButton"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
[System.Diagnostics.DebuggerDisplay("{ToString()}")]
public sealed partial class AsyncCommandButtonPropertyTests
{
    /// <summary>The button shows it is running exactly when the latest change says so.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsExecuting_MovesTheState() =>
        await Assert.That(static () => Gen.Bool.Array[1, 8].Sample(
            static changes =>
            {
                var button = new AsyncCommandButton();
                foreach (var isExecuting in changes)
                {
                    button.IsExecuting = isExecuting;
                }

                return button.State == CommandButtonState.Executing == changes[^1];
            },
            iter: 30,
            threads: 1)).ThrowsNothing();
}
