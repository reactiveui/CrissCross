// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks which actions an empty state offers.</summary>
public sealed class EmptyStateModelPropertyTests
{
    /// <summary>Checks an empty state offers an action only when it has both text and a command.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EmptyState_OffersCompleteActionsOnly()
    {
        var action = Gen.Select(Generators.OptionalText, Generators.OptionalCommand, Drawn.Of);
        var inputs = Gen.Select(Generators.OptionalText, Generators.OptionalText, Gen.Enum<EmptyStateVariant>(), action, action, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (title, message, variant, (firstText, first), (secondText, second)) = input;
            var state = new EmptyStateModel(title!, message, variant, firstText, first, secondText, second);
            return state.Title == title
                && state.Message == message
                && state.Variant == variant
                && state.PrimaryActionText == firstText
                && ReferenceEquals(state.PrimaryActionCommand, first)
                && state.SecondaryActionText == secondText
                && ReferenceEquals(state.SecondaryActionCommand, second)
                && state.HasPrimaryAction == (first is not null && !string.IsNullOrWhiteSpace(firstText))
                && state.HasSecondaryAction == (second is not null && !string.IsNullOrWhiteSpace(secondText))
                && new EmptyStateModel(title!) is { Variant: EmptyStateVariant.NoData, HasPrimaryAction: false, HasSecondaryAction: false };
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a missing title is kept and does not affect the actions.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullTitle_IsKept()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Generators.OptionalText, Generators.OptionalCommand, Drawn.Of), static input =>
        {
            var (action, command) = input;
            var model = new EmptyStateModel(null!, primaryActionText: action, primaryActionCommand: command);
            return model.Title is null && model.HasPrimaryAction == (command is not null && !string.IsNullOrWhiteSpace(action));
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
