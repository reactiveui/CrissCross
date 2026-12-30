// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Takes both sides of the choices in <c>Chip</c>.</summary>
public sealed partial class ChipPropertyTests
{
    /// <summary>A chip finds its group through other elements, and works without one or without a remove button.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Commands_AreSetWithOrWithoutAGroup()
    {
        const string removePart = "PART_RemoveButton";
        FrameworkElementFactory both = new(typeof(System.Windows.Controls.StackPanel));
        both.AppendChild(new(typeof(System.Windows.Controls.Button), "PART_SelectButton"));
        both.AppendChild(new(typeof(System.Windows.Controls.Button), removePart));
        Chip alone = new() { Template = new(typeof(Chip)) { VisualTree = both } };
        _ = alone.ApplyTemplate();
        alone.RaiseEvent(new(FrameworkElement.LoadedEvent));
        var single = alone.Template.FindName(removePart, alone) is ButtonBase;

        Chip bare = new() { Template = new(typeof(Chip)) { VisualTree = new(typeof(System.Windows.Controls.StackPanel)) } };
        _ = bare.ApplyTemplate();

        FrameworkElementFactory panel = new(typeof(System.Windows.Controls.StackPanel));
        panel.AppendChild(new(typeof(Chip)));
        ChipGroup group = new() { Template = new(typeof(ChipGroup)) { VisualTree = panel } };
        _ = group.ApplyTemplate();
        var host = (System.Windows.Controls.StackPanel)VisualTreeHelper.GetChild(group, 0);
        var chip = (Chip)host.Children[0];
        FrameworkElementFactory parts = new(typeof(System.Windows.Controls.StackPanel));
        parts.AppendChild(new(typeof(System.Windows.Controls.Button), removePart));
        chip.Template = new(typeof(Chip)) { VisualTree = parts };
        _ = chip.ApplyTemplate();
        chip.RaiseEvent(new(FrameworkElement.LoadedEvent));
        RecordingCommand command = new(true);
        group.RemoveChipCommand = command;
        var joined = ((ButtonBase)chip.Template.FindName(removePart, chip)).Command is not null;
        chip.RaiseEvent(new(FrameworkElement.UnloadedEvent));
        await Assert.That(single && joined).IsTrue();
    }
}
