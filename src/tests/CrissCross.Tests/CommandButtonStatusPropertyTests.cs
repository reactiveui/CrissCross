// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks command button statuses.</summary>
public sealed class CommandButtonStatusPropertyTests
{
    /// <summary>Checks every command button status, from the constructor and from each factory.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CommandStatus_ReportsInteractionAndErrors()
    {
        var error = Gen.Bool.Select(static present => present ? new InvalidOperationException("failed") : null);
        var inputs = Gen.Select(Gen.Enum<CommandButtonState>(), Gen.Bool, Gen.Bool, error, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (kind, canExecute, executing, failure) = input;
            var status = new CommandButtonStatus(kind, canExecute, executing, failure);
            var made = kind switch
            {
                CommandButtonState.Idle => CommandButtonStatus.Idle(canExecute),
                CommandButtonState.Executing => CommandButtonStatus.Executing(canExecute),
                CommandButtonState.Succeeded => CommandButtonStatus.Succeeded(canExecute),
                CommandButtonState.Failed => CommandButtonStatus.Failed(failure ?? new InvalidOperationException("made"), canExecute),
                _ => CommandButtonStatus.Cancelled(canExecute),
            };
            return status.State == kind
                && status.CanExecute == canExecute
                && status.IsExecuting == executing
                && ReferenceEquals(status.Error, failure)
                && status.IsInteractive == (canExecute && !executing)
                && status.HasError == (kind == CommandButtonState.Failed && failure is not null)
                && made.State == kind
                && made.CanExecute == canExecute
                && made.IsExecuting == (kind == CommandButtonState.Executing)
                && made.HasError == (kind == CommandButtonState.Failed);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
        await Assert.That(static () => CommandButtonStatus.Failed(null!, true)).Throws<ArgumentNullException>();
    }
}
