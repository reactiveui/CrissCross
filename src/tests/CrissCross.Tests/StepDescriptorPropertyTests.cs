// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks step descriptors.</summary>
public sealed class StepDescriptorPropertyTests
{
    /// <summary>The largest number of properties or messages to generate.</summary>
    private const int MaximumItems = 4;

    /// <summary>Validation messages of every severity.</summary>
    private static readonly Gen<ValidationMessage> Message = Gen.Enum<ValidationSeverity>()
        .Select(static severity => new ValidationMessage("field", "Field", "message", severity));

    /// <summary>Checks a step keeps a copy of its options and derives its flags.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Step_DerivesItsState()
    {
        var options = Gen.Select(
            Gen.Select(Gen.Enum<StepStatus>(), Gen.Bool, Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of),
            Gen.OneOf(Gen.Const((ValidationMessage[]?)null), Message.Array[0, MaximumItems].Select(static items => (ValidationMessage[]?)items)),
            Generators.OptionalCommand,
            Generators.OptionalCommand,
            static (flags, messages, enter, leave) => new StepDescriptorOptions
            {
                Status = flags.First,
                IsOptional = flags.Second,
                IsEnabled = flags.Third,
                CanEnter = flags.Fourth,
                CanLeave = flags.Fifth,
                ValidationMessages = messages,
                EnterCommand = enter,
                LeaveCommand = leave,
            });
        var inputs = Gen.Select(Generators.RequiredText, Generators.OptionalText, options, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (key, title, chosen) = input;
            var step = new StepDescriptor(key, title!, chosen);
            ValidationMessage[] messages = [.. chosen.ValidationMessages ?? []];
            var blocking = chosen.Status == StepStatus.Error || Count(messages, ValidationSeverity.Error) > 0;
            var shown = title ?? string.Empty;
            return step.Key == key.Trim()
                && step.Title == shown
                && step.Status == chosen.Status
                && step.IsOptional == chosen.IsOptional
                && step.IsEnabled == chosen.IsEnabled
                && step.CanEnter == chosen.CanEnter
                && step.CanLeave == chosen.CanLeave
                && step.ValidationMessages.SequenceEqual(messages)
                && !ReferenceEquals(step.ValidationMessages, chosen.ValidationMessages)
                && ReferenceEquals(step.EnterCommand, chosen.EnterCommand)
                && ReferenceEquals(step.LeaveCommand, chosen.LeaveCommand)
                && step.HasValidationMessages == messages.Length > 0
                && step.IsBlocking == blocking
                && step.IsCurrent == (chosen.Status == StepStatus.Active)
                && step.IsComplete == (chosen.Status is StepStatus.Completed or StepStatus.Skipped)
                && step.IsAvailable == (chosen.IsEnabled && chosen.CanEnter && !blocking)
                && step.DisplayTitle == (chosen.IsOptional ? $"{shown} (optional)" : shown);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a key and options are required, and a missing title is empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullArguments_AreRejectedOrEmpty()
    {
        var checkedInputs = PropertyCheck.Holds(Generators.RequiredText, static key =>
            Nulls.Rejected(() => _ = new StepDescriptor(null!, key), Nulls.Key)
            && Nulls.Rejected(() => _ = new StepDescriptor(null!, key, new()), Nulls.Key)
            && Nulls.Rejected(() => _ = new StepDescriptor(key, key, null!), Nulls.Options)
            && new StepDescriptor(key, null!) is { Title: "" }
            && new StepDescriptor(key, null!, new()) is { Title: "" });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Counts the messages of one severity.</summary>
    /// <param name="messages">The messages.</param>
    /// <param name="severity">The severity.</param>
    /// <returns>The count.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static int Count(ValidationMessage[] messages, ValidationSeverity severity) =>
        Array.FindAll(messages, candidate => candidate.Severity == severity).Length;
}
