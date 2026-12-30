// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>EmptyStateModel</c>.</summary>
public sealed partial class EmptyStateModelTests
{
    /// <summary>Checks an action is offered only with both its text and its command.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Actions_NeedBothTextAndCommand()
    {
        var command = new DelegateCommand();
        var noText = new EmptyStateModel("None", primaryActionCommand: command, secondaryActionCommand: command);
        var actions = new EmptyStateModel("None", primaryActionText: "Retry", primaryActionCommand: command, secondaryActionText: "Help", secondaryActionCommand: command);
        await Assert.That(noText.HasPrimaryAction).IsFalse();
        await Assert.That(noText.HasSecondaryAction).IsFalse();
        await Assert.That(actions.HasPrimaryAction).IsTrue();
        await Assert.That(actions.HasSecondaryAction).IsTrue();
    }

    /// <summary>Checks text without a command is not an action.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ActionTextWithoutACommand_IsNotOffered()
    {
        var noCommandAction = new EmptyStateModel("None", primaryActionText: "Retry");
        await Assert.That(noCommandAction.HasPrimaryAction).IsFalse();
    }
}
