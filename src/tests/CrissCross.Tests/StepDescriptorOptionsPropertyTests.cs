// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks the step options.</summary>
public sealed class StepDescriptorOptionsPropertyTests
{
    /// <summary>Checks the options keep what they are given and start as a pending, available step.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Options_KeepTheirValues()
    {
        var inputs = Gen.Select(Gen.Enum<StepStatus>(), Gen.Bool, Gen.Bool, Gen.Bool, Gen.Bool, Generators.OptionalCommand, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (status, optional, enabled, enter, leave, command) = input;
            ValidationMessage[] messages = [];
            var options = new StepDescriptorOptions
            {
                Status = status,
                IsOptional = optional,
                IsEnabled = enabled,
                CanEnter = enter,
                CanLeave = leave,
                ValidationMessages = messages,
                EnterCommand = command,
                LeaveCommand = command,
            };
            return options.Status == status
                && options.IsOptional == optional
                && options.IsEnabled == enabled
                && options.CanEnter == enter
                && options.CanLeave == leave
                && ReferenceEquals(options.ValidationMessages, messages)
                && ReferenceEquals(options.EnterCommand, command)
                && ReferenceEquals(options.LeaveCommand, command)
                && new StepDescriptorOptions() is { Status: StepStatus.Pending, IsOptional: false, IsEnabled: true, CanEnter: true, CanLeave: true, ValidationMessages: null };
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
