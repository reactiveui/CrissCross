// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.VisualTree;
using ReactiveUI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Appearance;
#else
using CrissCross.Avalonia.UI.Appearance;
#endif
using static CrissCross.Avalonia.UI.Tests.AvaloniaWorkflowTemplateFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ChipGroup</c>.</summary>
public sealed class ChipGroupTests
{
    /// <summary>Verifies a chip's own commands come before the group's commands.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ChipGroup_UsesModelCommandsBeforeGroupCommands()
    {
        ChipModel? selected = null;
        ChipModel? removed = null;
        var usedGroup = false;
        using var modelSelect = ReactiveCommand.Create<ChipModel>(chip => selected = chip);
        using var modelRemove = ReactiveCommand.Create<ChipModel>(chip => removed = chip);
        using var groupSelect = ReactiveCommand.Create<ChipModel>(_ => usedGroup = true);
        var model = new ChipModel("pump", "Pump 101", new() { IsRemovable = true, SelectCommand = modelSelect, RemoveCommand = modelRemove });
        var group = new Controls.ChipGroup { GroupState = new([model], ChipGroupSelectionMode.Single), SelectChipCommand = groupSelect };
        var window = new Window { Content = group };
        try
        {
            window.Show();
            window.UpdateLayout();
            var chip = FindVisual<Controls.Chip>(group, static _ => true);
            await Assert.That(HasText(chip, model.Text)).IsTrue();
            var select = FindVisual<Button>(chip, button => Equals(button.Content, model.Text));
            select.Command!.Execute(select.CommandParameter);
            await Assert.That(selected).IsSameReferenceAs(model);
            await Assert.That(usedGroup).IsFalse();
            var remove = FindVisual<Button>(chip, static button => Equals(button.Content, "\u00D7")); // multiplication sign
            remove.Command!.Execute(remove.CommandParameter);
            await Assert.That(removed).IsSameReferenceAs(model);
            chip.IsRemovable = false;
            await Assert.That(remove.IsVisible).IsFalse();
            group.GroupState = null;
            window.UpdateLayout();
            await Assert.That(group.ItemsSource is null).IsTrue();
            await Assert.That(HasVisual<Controls.Chip>(group, static _ => true)).IsFalse();
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>Verifies the group's select command serves a chip without one only when chips can be selected.</summary>
    /// <returns>The asynchronous test operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ChipGroup_LendsItsSelectCommandOnlyWhenChipsCanBeSelected()
    {
        using var groupSelect = ReactiveCommand.Create<ChipModel>(static _ => { });
        var model = new ChipModel("fan", "Fan 2");
        var group = new Controls.ChipGroup { GroupState = new([model], ChipGroupSelectionMode.Single), SelectChipCommand = groupSelect };
        var window = new Window { Content = group };
        try
        {
            window.Show();
            window.UpdateLayout();
            var chip = FindVisual<Controls.Chip>(group, static _ => true);
            var select = FindVisual<Button>(chip, button => Equals(button.Content, model.Text));
            await Assert.That(select.Command).IsSameReferenceAs(groupSelect);

            group.SelectionMode = ChipGroupSelectionMode.None;
            window.UpdateLayout();
            await Assert.That(select.Command).IsNull();
        }
        finally
        {
            window.Close();
        }
    }
}
