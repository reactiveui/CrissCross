// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Maui.UI.Tests.MauiUiControlBehaviorFixtures;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>ChipGroup</c>.</summary>
public sealed partial class ChipGroupTests
{
    /// <summary>Verifies that the chip state supplies the rendered buttons and that a click sends the chip key.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ChipGroup_State_RendersChipsAndInvokesSelectionCommand()
    {
        var command = new CaptureCommand();
        var target = new ChipGroup
        {
            SelectionCommand = command,
            State = new(
                [
                    new ChipModel(UrgentChipKey, "Urgent"),
                    new ChipModel("review", "Needs review", new ChipModelOptions { IsSelected = true }),],
                ChipGroupSelectionMode.Multiple),
        };

        _ = target.SelectChip(UrgentChipKey);

        await Assert.That(target.Children.Count).IsEqualTo(ExpectedRenderedItemCount);
        await Assert.That(target.SelectionMode).IsEqualTo(ChipGroupSelectionMode.Multiple);
        await Assert.That(GetButtonTexts(target)).IsEquivalentTo(["Urgent", "Needs review"]);
        await Assert.That(command.LastParameter).IsEqualTo(UrgentChipKey);
    }
}
