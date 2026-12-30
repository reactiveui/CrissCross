// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks which commands a stepper offers to the buttons of its items.</summary>
public sealed partial class StepperTests
{
    /// <summary>Items can use the command that jumps to a step, and no other.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task HasItemCommand_OnlyForJumping()
    {
        IItemCommandSource stepper = new Stepper();

        var seen = $"{stepper.HasItemCommand(nameof(Stepper.JumpToStepCommand))} {stepper.HasItemCommand(nameof(Stepper.NextStepCommand))}";

        await Assert.That(seen).IsEqualTo("True False");
    }
}
