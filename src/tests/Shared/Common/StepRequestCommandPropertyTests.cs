// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>CsCheck properties for <see cref="StepRequestCommand"/>.</summary>
public sealed class StepRequestCommandPropertyTests
{
    /// <summary>A step can be asked for exactly when it is available, and always by its key.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CanExecute_FollowsWhetherTheStepIsAvailable() =>
        await Assert.That(static () => Gen.Select(Gen.String[Gen.Char['a', 'z'], 1, 8], Gen.Bool, Gen.Bool, Drawn.Of).Sample(static (key, enabled, canEnter) =>
        {
            string? asked = null;
            StepRequestCommand command = new(value => asked = value);
            var step = new StepDescriptor(key, key, new StepDescriptorOptions { IsEnabled = enabled, CanEnter = canEnter });
            command.Execute(step);
            return command.CanExecute(step) == (enabled && canEnter) && command.CanExecute(key) && asked == key;
        })).ThrowsNothing();
}
