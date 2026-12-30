// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the chip copies its model.</summary>
public sealed class ChipPropertyTests
{
    /// <summary>Checks each bindable property and its CLR property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableProperties_MatchTheirProperties()
    {
        var models = OrNull(Word.Select(static word => new ChipModel(word, word)));
        var checks = BindablePropertyCheck.Holds(models, Chip.ModelProperty, static (Chip c) => c.Model, static (c, v) => c.Model = v)
            + BindablePropertyCheck.Holds(Gen.Bool, Chip.IsSelectedProperty, static (Chip c) => c.IsSelected, static (c, v) => c.IsSelected = v)
            + BindablePropertyCheck.Holds(Commands, Chip.RemoveCommandProperty, static (Chip c) => c.RemoveCommand, static (c, v) => c.RemoveCommand = v);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a model is copied and a missing model leaves the values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Model_IsCopiedToTheChip()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Word, Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (text, selected, removable, enabled) = input;
            var command = removable ? new RecordingCommand() : null;
            var model = new ChipModel(text, text, new() { IsSelected = selected, IsRemovable = removable, IsEnabled = enabled, RemoveCommand = command });
            var chip = new Chip { Model = model };
            var kept = ReferenceEquals(chip.Model, model);
            chip.Model = null;
            return kept
                && chip.Model is null
                && chip.Text == text
                && chip.IsSelected == selected
                && ReferenceEquals(chip.RemoveCommand, command)
                && chip.IsEnabled == model.IsInteractive;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
