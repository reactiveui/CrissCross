// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.Maui.UI.Controls;
#else
using CrissCross.Maui.UI.Controls;
#endif

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <see cref="CommandStateButtonOperations"/>.</summary>
public sealed class CommandStateButtonOperationsTests
{
    /// <summary>Starting and finishing a command moves the state of the button.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsExecutingChanged_MovesTheState()
    {
        var button = new CommandButton();

        CommandStateButtonOperations.IsExecutingChanged(button, false, true);
        var running = button.State;
        CommandStateButtonOperations.IsExecutingChanged(button, true, false);

        await Assert.That(running).IsEqualTo(CommandButtonState.Executing);
        await Assert.That(button.State).IsNotEqualTo(CommandButtonState.Executing);
    }
}
