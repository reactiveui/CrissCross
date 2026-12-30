// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="CommandButtonState"/>.</summary>
[System.Diagnostics.DebuggerDisplay("{DebuggerDisplay,nq}")]
public class CommandButtonStateTests
{
    /// <summary>Gets a debugger-safe representation of this test fixture.</summary>
    [System.Diagnostics.DebuggerBrowsable(System.Diagnostics.DebuggerBrowsableState.Never)]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Verifies that a running command disables interaction without displaying an error.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task CommandButtonStatus_Executing_IsNotInteractiveAndHasNoError()
    {
        var status = CommandButtonStatus.Executing(canExecute: true);

        await Assert.That(status.State).IsEqualTo(CommandButtonState.Executing);
        await Assert.That(status.IsExecuting).IsTrue();
        await Assert.That(status.IsInteractive).IsFalse();
        await Assert.That(status.HasError).IsFalse();
    }

    /// <summary>Verifies that a failed command shows its error while remaining interactive if it can run again.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task CommandButtonStatus_Failed_ExposesErrorAndStaysInteractiveWhenCommandCanExecute()
    {
        var exception = new InvalidOperationException("boom");
        var status = CommandButtonStatus.Failed(exception, canExecute: true);

        await Assert.That(status.State).IsEqualTo(CommandButtonState.Failed);
        await Assert.That(status.Error).IsEqualTo(exception);
        await Assert.That(status.HasError).IsTrue();
        await Assert.That(status.IsInteractive).IsTrue();
    }
}
