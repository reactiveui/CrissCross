// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>CommandButtonStatus</c>.</summary>
public sealed class CommandButtonStatusTests
{
    /// <summary>Exercises every command-status factory and error guard.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task CommandButtonStatus_Factories_ProjectEveryStateAndGuardNullErrors()
    {
        var idle = CommandButtonStatus.Idle(false);
        var succeeded = CommandButtonStatus.Succeeded(true);
        var cancelled = CommandButtonStatus.Cancelled(true);
        var failedWithoutError = new CommandButtonStatus(CommandButtonState.Failed, true, false);

        await Assert.That(idle.State).IsEqualTo(CommandButtonState.Idle);
        await Assert.That(idle.IsInteractive).IsFalse();
        await Assert.That(succeeded.State).IsEqualTo(CommandButtonState.Succeeded);
        await Assert.That(succeeded.IsInteractive).IsTrue();
        await Assert.That(cancelled.State).IsEqualTo(CommandButtonState.Cancelled);
        await Assert.That(failedWithoutError.HasError).IsFalse();
        await Assert
            .That(static () => CommandButtonStatus.Failed(null!, true))
            .Throws<ArgumentNullException>();
    }
}
