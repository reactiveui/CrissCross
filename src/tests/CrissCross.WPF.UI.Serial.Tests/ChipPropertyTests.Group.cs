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

/// <summary>Checks a chip inside a group.</summary>
public sealed partial class ChipPropertyTests
{
    /// <summary>A loaded chip takes its commands from its group and leaves the group when unloaded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Loaded_TakesTheCommandsOfTheGroup()
    {
        ChipGroup group = new() { Template = new(typeof(ChipGroup)) { VisualTree = new(typeof(Chip)) } };
        _ = group.ApplyTemplate();
        var chip = (Chip)VisualTreeHelper.GetChild(group, 0);
        FrameworkElementFactory parts = new(typeof(System.Windows.Controls.StackPanel));
        parts.AppendChild(new(typeof(System.Windows.Controls.Button), "PART_SelectButton"));
        parts.AppendChild(new(typeof(System.Windows.Controls.Button), "PART_RemoveButton"));
        chip.Template = new(typeof(Chip)) { VisualTree = parts };
        _ = chip.ApplyTemplate();
        var remove = (ButtonBase)chip.Template.FindName("PART_RemoveButton", chip);
        chip.RaiseEvent(new(FrameworkElement.LoadedEvent));
        RecordingCommand command = new(true);
        group.RemoveChipCommand = command;
        var joined = remove.Command is not null;
        chip.RaiseEvent(new(FrameworkElement.LoadedEvent));
        chip.RaiseEvent(new(FrameworkElement.UnloadedEvent));
        chip.RaiseEvent(new(FrameworkElement.UnloadedEvent));
        var kept = remove.Command;
        group.RemoveChipCommand = null;
        await Assert.That(joined && ReferenceEquals(remove.Command, kept)).IsTrue();
    }
}
