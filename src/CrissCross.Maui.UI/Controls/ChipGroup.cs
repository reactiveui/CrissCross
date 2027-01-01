// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>A group of chip buttons built from a <see cref="ChipGroupState"/>. A chip is a small, compact label.</summary>
[System.Diagnostics.DebuggerDisplay("ChipGroup: {State}")]
public class ChipGroup : FlexLayout
{
    /// <summary>Bindable property for <see cref="State"/>.</summary>
    public static readonly BindableProperty StateProperty = BindableProperty.Create(
        nameof(State),
        typeof(ChipGroupState),
        typeof(ChipGroup),
        propertyChanged: static (bindable, _, newValue) => ((ChipGroup)bindable).ApplyState((ChipGroupState?)newValue));

    /// <summary>Bindable property for <see cref="SelectionMode"/>.</summary>
    public static readonly BindableProperty SelectionModeProperty = BindableProperty.Create(
        nameof(SelectionMode),
        typeof(ChipGroupSelectionMode),
        typeof(ChipGroup),
        ChipGroupSelectionMode.None);

    /// <summary>Bindable property for <see cref="SelectionCommand"/>.</summary>
    public static readonly BindableProperty SelectionCommandProperty = BindableProperty.Create(
        nameof(SelectionCommand),
        typeof(ICommand),
        typeof(ChipGroup));

    /// <summary>Bindable property for <see cref="RemoveCommand"/>.</summary>
    public static readonly BindableProperty RemoveCommandProperty = BindableProperty.Create(
        nameof(RemoveCommand),
        typeof(ICommand),
        typeof(ChipGroup));

    /// <summary>Gets or sets the state that lists the chips to show, or <see langword="null"/> to show none.</summary>
    /// <remarks>Setting the state updates the buttons and sets <see cref="SelectionMode"/> from the state.</remarks>
    public ChipGroupState? State
    {
        get => (ChipGroupState?)GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    /// <summary>Gets or sets the selection mode of the chip group. The default is <see cref="ChipGroupSelectionMode.None"/>.</summary>
    public ChipGroupSelectionMode SelectionMode
    {
        get => (ChipGroupSelectionMode)GetValue(SelectionModeProperty);
        set => SetValue(SelectionModeProperty, value);
    }

    /// <summary>Gets or sets the command run with the chip key when a chip without its own select command is selected.</summary>
    public ICommand? SelectionCommand
    {
        get => (ICommand?)GetValue(SelectionCommandProperty);
        set => SetValue(SelectionCommandProperty, value);
    }

    /// <summary>Gets or sets the command run with the chip key when a chip without its own remove command is removed.</summary>
    public ICommand? RemoveCommand
    {
        get => (ICommand?)GetValue(RemoveCommandProperty);
        set => SetValue(RemoveCommandProperty, value);
    }

    /// <summary>Selects a chip by key. It runs the chip select command, or <see cref="SelectionCommand"/> when the chip has none.</summary>
    /// <param name="key">The key of the chip.</param>
    /// <returns><c>true</c> when a command ran; <c>false</c> when the chip is missing or disabled, or no command can run.</returns>
    public bool SelectChip(string key)
    {
        var chip = State?.GetChip(key);
        if (chip?.IsEnabled != true)
        {
            return false;
        }

        var command = ChipCommands.Select(chip.SelectCommand, SelectionCommand, SelectionMode);
        return CommandExecution.TryExecute(command, chip.Key);
    }

    /// <summary>Asks to remove a chip by key. It runs the chip remove command, or <see cref="RemoveCommand"/> when the chip has none.</summary>
    /// <param name="key">The key of the chip.</param>
    /// <returns><c>true</c> when a command ran; <c>false</c> when the chip is missing, disabled or not removable, or no command can run.</returns>
    public bool RemoveChip(string key)
    {
        var chip = State?.GetChip(key);
        if (chip?.IsEnabled != true || !chip.IsRemovable)
        {
            return false;
        }

        var command = ChipCommands.Remove(chip.RemoveCommand, RemoveCommand);
        return CommandExecution.TryExecute(command, chip.Key);
    }

    /// <summary>Updates the child buttons and the selection mode to match a state.</summary>
    /// <param name="state">The chip group state, or <see langword="null"/> to remove all buttons.</param>
    private void ApplyState(ChipGroupState? state)
    {
        // Writing the mode boxes it, and a new state seldom changes it.
        var mode = state?.SelectionMode ?? ChipGroupSelectionMode.None;
        if (SelectionMode != mode)
        {
            SelectionMode = mode;
        }

        var chips = state?.Chips;
        var count = chips?.Count ?? 0;
        while (Children.Count > count)
        {
            Children.RemoveAt(Children.Count - 1);
        }

        // The buttons are kept, so a new state only changes what they show.
        for (var index = 0; index < count; index++)
        {
            if (index == Children.Count)
            {
                Children.Add(CreateChipButton());
            }

            var chip = chips![index];
            var button = (Button)Children[index];
            button.Text = chip.Text;
            button.IsEnabled = chip.IsEnabled;
            button.CommandParameter = chip.Key;
        }
    }

    /// <summary>Creates a button that selects the chip whose key is its command parameter.</summary>
    /// <returns>The button.</returns>
    private Button CreateChipButton()
    {
        var button = new Button();
        button.Command = new Command(() => SelectChip((string)button.CommandParameter));
        return button;
    }
}
