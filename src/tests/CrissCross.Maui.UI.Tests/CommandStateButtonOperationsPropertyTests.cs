// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using CrissCross.Reactive.Maui.UI.Controls;
#else
using CrissCross.Maui.UI.Controls;
#endif

namespace CrissCross.Maui.UI.Tests;

/// <summary>Property tests for <see cref="CommandStateButtonOperations"/>.</summary>
public sealed class CommandStateButtonOperationsPropertyTests
{
    /// <summary>The button shows it is running exactly when the latest change says so.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsExecutingChanged_FollowsTheLatestChange() =>
        await Assert.That(static () => Gen.Bool.Array[1, 8].Sample(
            static changes =>
            {
                var button = new AsyncCommandButton();
                foreach (var isExecuting in changes)
                {
                    CommandStateButtonOperations.IsExecutingChanged(button, !isExecuting, isExecuting);
                }

                return button.State == CommandButtonState.Executing == changes[^1];
            })).ThrowsNothing();
}
