// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks a chip keeps its options and only offers the actions it can perform.</summary>
public sealed class ChipModelPropertyTests
{
    /// <summary>Checks a chip keeps its options and only offers the actions it can perform.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Chip_OffersTheActionsItCanPerform()
    {
        var options = Gen.Select(
            Gen.Bool,
            Gen.Bool,
            Gen.Bool,
            Gen.OneOf<object?>(null, "icon"),
            Generators.OptionalCommand,
            Generators.OptionalCommand,
            static (selected, removable, enabled, icon, remove, select) => new ChipModelOptions
            {
                IsSelected = selected,
                IsRemovable = removable,
                IsEnabled = enabled,
                Icon = icon,
                RemoveCommand = remove,
                SelectCommand = select,
            });

        var checkedInputs = PropertyCheck.Holds(Gen.Select(Generators.RequiredText, Generators.RequiredText, options, Drawn.Of), static input =>
        {
            var (key, text, chosen) = input;
            var chip = new ChipModel(key, text, chosen);
            var plain = new ChipModel(key, text);
            var canRemove = chosen is { IsEnabled: true, IsRemovable: true, RemoveCommand: not null };
            return chip.Key == key
                && chip.Text == text
                && chip.IsSelected == chosen.IsSelected
                && chip.IsRemovable == chosen.IsRemovable
                && chip.IsEnabled == chosen.IsEnabled
                && ReferenceEquals(chip.Icon, chosen.Icon)
                && ReferenceEquals(chip.RemoveCommand, chosen.RemoveCommand)
                && ReferenceEquals(chip.SelectCommand, chosen.SelectCommand)
                && chip.HasIcon == chosen.Icon is not null
                && chip.CanRemove == canRemove
                && chip.IsInteractive == (chosen.IsEnabled && (chosen.SelectCommand is not null || canRemove || chosen.IsSelected))
                && plain is { IsEnabled: true, IsSelected: false, IsRemovable: false, IsInteractive: false, CanRemove: false, HasIcon: false };
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks missing options are rejected, and a missing key or text is kept as given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullArguments_AreRejectedOrKept()
    {
        var checkedInputs = PropertyCheck.Holds(Generators.OptionalText, static text =>
            Nulls.Rejected(() => _ = new ChipModel(text!, text!, null!), Nulls.Options)
            && new ChipModel(null!, text!) is { Key: null }
            && new ChipModel(text!, null!) is { Text: null }
            && new ChipModel(null!, null!, new()) is { Key: null, Text: null });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
