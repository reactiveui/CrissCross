// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>CommandButton</c>.</summary>
public sealed partial class CommandButtonTests
{
    /// <summary>Verifies that setting the executing flag switches the command button to its running state.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task CommandButton_SettingIsExecuting_TransitionsToExecutingState()
    {
        var button = new CommandButton { IsExecuting = true };

        await Assert.That(button.State).IsEqualTo(CommandButtonState.Executing);
    }
}
