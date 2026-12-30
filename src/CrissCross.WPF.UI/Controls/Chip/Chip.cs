// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Shows a compact label with an optional icon and actions to select or remove it.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public partial class Chip : Control
{
    /// <summary>Property for <see cref="Text"/>.</summary>
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text),
        typeof(string),
        typeof(Chip),
        new(string.Empty));

    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(object),
        typeof(Chip),
        new(null));

    /// <summary>Property for <see cref="IsSelected"/>.</summary>
    public static readonly DependencyProperty IsSelectedProperty = DependencyProperty.Register(
        nameof(IsSelected),
        typeof(bool),
        typeof(Chip),
        new(false));

    /// <summary>Property for <see cref="IsRemovable"/>.</summary>
    public static readonly DependencyProperty IsRemovableProperty = DependencyProperty.Register(
        nameof(IsRemovable),
        typeof(bool),
        typeof(Chip),
        new(false));

    /// <summary>Property for <see cref="SelectCommand"/>.</summary>
    public static readonly DependencyProperty SelectCommandProperty = DependencyProperty.Register(
        nameof(SelectCommand),
        typeof(ICommand),
        typeof(Chip),
        new(null, static (d, _) => ((Chip)d).UpdateCommands()));

    /// <summary>Property for <see cref="RemoveCommand"/>.</summary>
    public static readonly DependencyProperty RemoveCommandProperty = DependencyProperty.Register(
        nameof(RemoveCommand),
        typeof(ICommand),
        typeof(Chip),
        new(null, static (d, _) => ((Chip)d).UpdateCommands()));

    /// <summary>The name of the template button that selects the chip.</summary>
    private const string SelectButtonPart = "PART_SelectButton";

    /// <summary>The name of the template button that removes the chip.</summary>
    private const string RemoveButtonPart = "PART_RemoveButton";

    /// <summary>The group that shows the chip, while it is loaded inside one.</summary>
    private ChipGroup? _group;

    /// <summary>Initializes a new instance of the <see cref="Chip"/> class.</summary>
    public Chip()
    {
        Loaded += static (sender, _) => ((Chip)sender).JoinGroup();
        Unloaded += static (sender, _) => ((Chip)sender).LeaveGroup();
    }

    /// <summary>Copies the new model's values to the chip without replacing property bindings.</summary>
    /// <param name="dependencyObject">The chip whose model changed.</param>
    /// <param name="args">The property change. If it contains no new model, the chip keeps its current values.</param>
    private static void OnModelChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
    {
        var chip = (Chip)dependencyObject;
        if (args.NewValue is not ChipModel model)
        {
            return;
        }

        chip.SetCurrentValue(TextProperty, model.Text);
        chip.SetCurrentValue(IconProperty, model.Icon);
        chip.SetCurrentValue(IsSelectedProperty, model.IsSelected);
        chip.SetCurrentValue(IsEnabledProperty, model.IsEnabled);
        chip.SetCurrentValue(IsRemovableProperty, model.IsRemovable);
        chip.SetCurrentValue(SelectCommandProperty, model.SelectCommand);
        chip.SetCurrentValue(RemoveCommandProperty, model.RemoveCommand);
    }

    /// <summary>Gives the template buttons the chip's commands, or those of its group.</summary>
    private void UpdateCommands()
    {
        if (GetTemplateChild(SelectButtonPart) is ButtonBase select)
        {
            select.Command = ChipCommands.Select(SelectCommand, _group?.SelectChipCommand, _group?.SelectionMode ?? ChipGroupSelectionMode.None);
        }

        if (GetTemplateChild(RemoveButtonPart) is not ButtonBase remove)
        {
            return;
        }

        remove.Command = ChipCommands.Remove(RemoveCommand, _group?.RemoveChipCommand);
    }

    /// <summary>Finds the group that shows the chip and follows its commands.</summary>
    private void JoinGroup()
    {
        LeaveGroup();
        for (var parent = VisualTreeHelper.GetParent(this); parent is not null; parent = VisualTreeHelper.GetParent(parent))
        {
            if (parent is not ChipGroup group)
            {
                continue;
            }

            _group = group;
            group.CommandsChanged += OnGroupCommandsChanged;
            break;
        }

        UpdateCommands();
    }

    /// <summary>Stops following the group.</summary>
    private void LeaveGroup()
    {
        if (_group is null)
        {
            return;
        }

        _group.CommandsChanged -= OnGroupCommandsChanged;
        _group = null;
    }

    /// <summary>Takes up the group's new commands or selection mode.</summary>
    /// <param name="sender">The group.</param>
    /// <param name="e">Not used.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnGroupCommandsChanged(object? sender, EventArgs e) => UpdateCommands();
}
