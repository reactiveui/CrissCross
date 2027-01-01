// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Avalonia;
using Avalonia.Data;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Represents a compact single-selection control for mode switching.</summary>
[System.Diagnostics.DebuggerDisplay("SegmentedControl: {SelectionState}")]
public class SegmentedControl : global::Avalonia.Controls.ListBox
{
    /// <summary>Property for <see cref="SelectionState"/>.</summary>
    public static readonly StyledProperty<SegmentedSelectionState?> SelectionStateProperty = AvaloniaProperty.Register<
        SegmentedControl,
        SegmentedSelectionState?
    >(nameof(SelectionState));

    /// <summary>Property for <see cref="SelectedKey"/>.</summary>
    public static readonly StyledProperty<string?> SelectedKeyProperty = AvaloniaProperty.Register<
        SegmentedControl,
        string?
    >(nameof(SelectedKey), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Property for <see cref="SelectionChangedCommand"/>.</summary>
    public static readonly StyledProperty<ICommand?> SelectionChangedCommandProperty = AvaloniaProperty.Register<
        SegmentedControl,
        ICommand?
    >(nameof(SelectionChangedCommand));

    /// <summary>Tracks state-driven updates so they do not replay the selection command.</summary>
    private UpdateState _state;

    /// <summary>Gets or sets the shared segmented selection state.</summary>
    public SegmentedSelectionState? SelectionState
    {
        get => GetValue(SelectionStateProperty);
        set => SetValue(SelectionStateProperty, value);
    }

    /// <summary>Gets or sets the selected segment key.</summary>
    public string? SelectedKey
    {
        get => GetValue(SelectedKeyProperty);
        set => SetValue(SelectedKeyProperty, value);
    }

    /// <summary>Gets or sets the command invoked when a segment is selected.</summary>
    public ICommand? SelectionChangedCommand
    {
        get => GetValue(SelectionChangedCommandProperty);
        set => SetValue(SelectionChangedCommandProperty, value);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        ArgumentExceptionHelper.ThrowIfNull(change);

        base.OnPropertyChanged(change);

        if (change.Property == SelectionStateProperty)
        {
            if (change.GetNewValue<SegmentedSelectionState?>() is { } state)
            {
                ItemsSource = state.Items;
                SetCurrentValue(SelectedKeyProperty, state.SelectedKey);
                SynchronizeSelection(state.SelectedKey);
            }

            return;
        }

        if (change.Property == SelectedKeyProperty)
        {
            SynchronizeSelection(change.GetNewValue<string?>());
            return;
        }

        if (change.Property != SelectedItemProperty
            || _state.IsUpdating
            || change.GetNewValue<object?>() is not SegmentItem { IsEnabled: true } item)
        {
            return;
        }

        SetCurrentValue(SelectedKeyProperty, item.Key);
        ExecuteSelectionChanged(item.Key);
    }

    /// <summary>Executes the reactive selection callback for a user-selected key.</summary>
    /// <param name="selectedKey">The selected segment key.</param>
    private void ExecuteSelectionChanged(string selectedKey) => _ = CommandExecution.TryExecute(SelectionChangedCommand, selectedKey);

    /// <summary>Selects the item matching a stable segment key.</summary>
    /// <param name="selectedKey">The segment key to select.</param>
    private void SynchronizeSelection(string? selectedKey)
    {
        var state = SelectionState;
        if (state is null)
        {
            return;
        }

        SegmentItem? selectedItem = null;
        var items = state.Items;
        for (var index = 0; index < items.Count; index++)
        {
            var item = items[index];
            if (!string.Equals(item.Key, selectedKey, StringComparison.Ordinal))
            {
                continue;
            }

            selectedItem = item;
            break;
        }

        _state = new(true);
        SelectedItem = selectedItem;
        _state = default;
    }
}
