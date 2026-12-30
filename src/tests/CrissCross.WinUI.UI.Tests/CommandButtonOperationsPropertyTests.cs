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

/// <summary>Checks the content chosen for any state.</summary>
public sealed class CommandButtonOperationsPropertyTests
{
    /// <summary>Only an executing or failed command replaces the resting content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectContent_ReplacesOnlyWhileExecutingOrFailed() =>
        await Assert.That(static () => Gen.Enum<CommandButtonState>().Sample(static state =>
        {
            var expected = state switch
            {
                CommandButtonState.Executing => "busy",
                CommandButtonState.Failed => "error",
                _ => "rest",
            };
            return Equals(CommandButtonOperations.SelectContent(state, "rest", "busy", "error"), expected);
        })).ThrowsNothing();
}
