// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows a compact label with an optional icon and actions to select or remove it.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[TemplateVisualState(GroupName = "IconStates", Name = "IconAndContent")]
[TemplateVisualState(GroupName = "IconStates", Name = "IconOnly")]
[TemplateVisualState(GroupName = "IconStates", Name = "NoIcon")]
[TemplateVisualState(GroupName = "SelectionStates", Name = "Selected")]
[TemplateVisualState(GroupName = "SelectionStates", Name = "Unselected")]
[TemplateVisualState(GroupName = "RemoveStates", Name = "Removable")]
[TemplateVisualState(GroupName = "RemoveStates", Name = "NotRemovable")]
[TemplatePart(Name = SelectButtonPart, Type = typeof(ButtonBase))]
[TemplatePart(Name = RemoveButtonPart, Type = typeof(ButtonBase))]
public partial class Chip : Control
{
    /// <summary>Property for <see cref="Text"/>.</summary>
    public static readonly DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text),
        typeof(string),
        typeof(Chip),
        new(string.Empty, static (d, _) => ((Chip)d).UpdateStates()));

    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(object),
        typeof(Chip),
        new(null, static (d, _) => ((Chip)d).UpdateStates()));

    /// <summary>Property for <see cref="IsSelected"/>.</summary>
    public static readonly DependencyProperty IsSelectedProperty = DependencyProperty.Register(
        nameof(IsSelected),
        typeof(bool),
        typeof(Chip),
        new(false, static (d, _) => ((Chip)d).UpdateStates()));

    /// <summary>Property for <see cref="IsRemovable"/>.</summary>
    public static readonly DependencyProperty IsRemovableProperty = DependencyProperty.Register(
        nameof(IsRemovable),
        typeof(bool),
        typeof(Chip),
        new(false, static (d, _) => ((Chip)d).UpdateStates()));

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

    /// <summary>The name of the button that selects the chip.</summary>
    private const string SelectButtonPart = "PART_SelectButton";

    /// <summary>The name of the button that removes the chip.</summary>
    private const string RemoveButtonPart = "PART_RemoveButton";

    /// <summary>The values that change.</summary>
    private ChipState _state;

    /// <summary>Initializes a new instance of the <see cref="Chip"/> class.</summary>
    public Chip()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(Chip));
        Loaded += static (sender, _) => ((Chip)sender).JoinGroup();
        Unloaded += UnloadedEvents.Create<Chip>(static element => element.LeaveGroup());
    }

    /// <summary>Chooses the command that selects a chip.</summary>
    /// <param name="own">The command of the chip.</param>
    /// <param name="group">The command of the group.</param>
    /// <param name="mode">How many chips the group lets users select.</param>
    /// <returns>The command of the chip, or that of a group with selectable chips.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static ICommand? GetSelectCommand(ICommand? own, ICommand? group, ChipGroupSelectionMode mode) =>
        ChipCommands.Select(own, group, mode);

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _state = _state with
        {
            SelectButton = GetTemplateChild(SelectButtonPart) as ButtonBase,
            RemoveButton = GetTemplateChild(RemoveButtonPart) as ButtonBase,
        };
        UpdateCommands();
        UpdateStates();
    }

    /// <summary>Copies the new model's values to the chip without replacing property bindings.</summary>
    /// <param name="dependencyObject">The chip whose model changed.</param>
    /// <param name="args">The property change. If it contains no new model, the chip keeps its current values.</param>
    private static void OnModelChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
    {
        if (dependencyObject is not Chip chip || args.NewValue is not ChipModel model)
        {
            return;
        }

        chip.SetValue(TextProperty, model.Text);
        chip.SetValue(IconProperty, model.Icon);
        chip.SetValue(IsSelectedProperty, model.IsSelected);
        chip.SetValue(IsEnabledProperty, model.IsEnabled);
        chip.SetValue(IsRemovableProperty, model.IsRemovable);
        chip.SetValue(SelectCommandProperty, model.SelectCommand);
        chip.SetValue(RemoveCommandProperty, model.RemoveCommand);
    }

    /// <summary>Uses the commands of the group for the actions without a command of their own.</summary>
    private void UpdateCommands()
    {
        if (_state.SelectButton is not null)
        {
            _state.SelectButton.Command = GetSelectCommand(SelectCommand, _state.Group?.SelectChipCommand, _state.Group?.SelectionMode ?? ChipGroupSelectionMode.None);
        }

        if (_state.RemoveButton is null)
        {
            return;
        }

        _state.RemoveButton.Command = ChipCommands.Remove(RemoveCommand, _state.Group?.RemoveChipCommand);
    }

    /// <summary>Finds the group that shows the chip.</summary>
    private void JoinGroup()
    {
        LeaveGroup();
        for (var parent = VisualTreeHelper.GetParent(this); parent is not null; parent = VisualTreeHelper.GetParent(parent))
        {
            if (parent is not ChipGroup group)
            {
                continue;
            }

            _state = _state with { Group = group };
            group.CommandsChanged += OnGroupCommandsChanged;
            break;
        }

        UpdateCommands();
    }

    /// <summary>Stops using the commands of the group.</summary>
    private void LeaveGroup()
    {
        if (_state.Group is null)
        {
            return;
        }

        _state.Group.CommandsChanged -= OnGroupCommandsChanged;
        _state = _state with { Group = null };
    }

    /// <summary>Uses the new commands of the group.</summary>
    /// <param name="sender">The group.</param>
    /// <param name="e">The event data, which is not used.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnGroupCommandsChanged(object? sender, EventArgs e) => UpdateCommands();

    /// <summary>Shows the icon, the selection and the remove button.</summary>
    private void UpdateStates()
    {
        IconStates.Update(this, Icon, Text);
        _ = VisualStateManager.GoToState(this, IsSelected ? "Selected" : "Unselected", false);
        _ = VisualStateManager.GoToState(this, IsRemovable ? "Removable" : "NotRemovable", false);
    }
}
