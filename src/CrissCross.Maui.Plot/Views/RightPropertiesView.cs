// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using Microsoft.Maui.Controls;
using Label = Microsoft.Maui.Controls.Label;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>Native MAUI editor for the selected plot object's appearance.</summary>
[System.Diagnostics.DebuggerDisplay("RightPropertiesView: {ViewModel}")]
public sealed class RightPropertiesView : ContentView, IDisposable
{
    /// <summary>Identifies the editor view model.</summary>
    public static readonly BindableProperty ViewModelProperty = BindableProperty.Create(
        nameof(ViewModel),
        typeof(RightPropertiesViewModel),
        typeof(RightPropertiesView),
        propertyChanged: static (source, previous, current) => ((RightPropertiesView)source).ObserveModel());

    /// <summary>Stores the save action.</summary>
    private readonly Button _save = new() { Text = "Save appearance" };

    /// <summary>The values that change while the object is in use.</summary>
    private RightPropertiesViewState _state;

    /// <summary>Initializes a new instance of the <see cref="RightPropertiesView"/> class.</summary>
    public RightPropertiesView()
    {
        ItemNameTextBox = new();
        LineWidthNumberBox = new() { Keyboard = Keyboard.Numeric };
        ColorsComboBox = new() { Title = "Color" };
        VisibilityComboBox = new() { Title = "Visibility" };
        VerticalStackLayout layout = new() { new Label { Text = "Selected plot item" } };
        layout.Add(ItemNameTextBox);
        layout.Add(LineWidthNumberBox);
        layout.Add(ColorsComboBox);
        layout.Add(VisibilityComboBox);
        layout.Add(_save);
        Content = layout;
        ItemNameTextBox.TextChanged += EditorChanged;
        LineWidthNumberBox.TextChanged += EditorChanged;
        ColorsComboBox.SelectedIndexChanged += SelectionChanged;
        VisibilityComboBox.SelectedIndexChanged += SelectionChanged;
        Loaded += ViewLoaded;
        Unloaded += ViewUnloaded;
        ViewModel = new();
    }

    /// <summary>Gets or sets the selected appearance view model.</summary>
    public RightPropertiesViewModel? ViewModel
    {
        get => (RightPropertiesViewModel?)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <summary>Gets the binding root.</summary>
    public RightPropertiesViewModel? BindingRoot => ViewModel;

    /// <summary>Gets the item name entry.</summary>
    public Entry ItemNameTextBox { get; }

    /// <summary>Gets the line width entry.</summary>
    public Entry LineWidthNumberBox { get; }

    /// <summary>Gets the color picker.</summary>
    public Picker ColorsComboBox { get; }

    /// <summary>Gets the visibility picker.</summary>
    public Picker VisibilityComboBox { get; }

    /// <inheritdoc />
    public void Dispose()
    {
        StopObserving();
        Loaded -= ViewLoaded;
        Unloaded -= ViewUnloaded;
        ItemNameTextBox.TextChanged -= EditorChanged;
        LineWidthNumberBox.TextChanged -= EditorChanged;
        ColorsComboBox.SelectedIndexChanged -= SelectionChanged;
        VisibilityComboBox.SelectedIndexChanged -= SelectionChanged;
        ViewModel?.Dispose();
        GC.SuppressFinalize(this);
    }

    /// <summary>Reconnects editor observations.</summary>
    /// <param name="sender">The control.</param>
    /// <param name="args">The event.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ViewLoaded(object? sender, EventArgs args) => ObserveModel();

    /// <summary>Disconnects editor observations.</summary>
    /// <param name="sender">The control.</param>
    /// <param name="args">The event.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ViewUnloaded(object? sender, EventArgs args) => StopObserving();

    /// <summary>Observes the selected model without reflection.</summary>
    private void ObserveModel()
    {
        StopObserving();
        _state = _state with { ObservedModel = ViewModel };
        if (_state.ObservedModel is not { } model)
        {
            return;
        }

        model.PropertyChanged += ModelChanged;
        ((INotifyCollectionChanged)model.LineColors).CollectionChanged += ChoicesChanged;
        ((INotifyCollectionChanged)model.Visibilities).CollectionChanged += ChoicesChanged;
        _save.Command = model.SaveConfiguration;
        BindingContext = model;
        UpdateEditors();
    }

    /// <summary>Releases model and collection observations.</summary>
    private void StopObserving()
    {
        if (_state.ObservedModel is not { } model)
        {
            return;
        }

        model.PropertyChanged -= ModelChanged;
        ((INotifyCollectionChanged)model.LineColors).CollectionChanged -= ChoicesChanged;
        ((INotifyCollectionChanged)model.Visibilities).CollectionChanged -= ChoicesChanged;
        _state = _state with { ObservedModel = null };
    }

    /// <summary>Copies model values into native editors.</summary>
    private void UpdateEditors()
    {
        if (_state.ObservedModel is not { } model)
        {
            return;
        }

        _state = _state with { UpdatingEditors = true };
        try
        {
            if (ColorsComboBox.ItemsSource is not string[] colors || !colors.SequenceEqual(model.LineColors))
            {
                ColorsComboBox.ItemsSource = model.LineColors.ToArray();
            }

            if (VisibilityComboBox.ItemsSource is not string[] visibilities || !visibilities.SequenceEqual(model.Visibilities))
            {
                VisibilityComboBox.ItemsSource = model.Visibilities.ToArray();
            }

            ItemNameTextBox.Text = model.ItemName;
            LineWidthNumberBox.Text = model.LineWidth.ToString(CultureInfo.CurrentCulture);
            ColorsComboBox.SelectedItem = model.LineColor;
            VisibilityComboBox.SelectedItem = model.ItemVisibility;
        }
        finally
        {
            _state = _state with { UpdatingEditors = false };
        }
    }

    /// <summary>Refreshes editors on their native dispatcher. A refresh that a change in an editor caused is queued,
    /// because a picker applies a value that is written to it inside its own change event only after the event
    /// returns. The value then looks like a new choice, and the editor and the view model can swap two values forever.</summary>
    private void RefreshEditors()
    {
        if (_state.Editing || _state.UpdatingEditors || Dispatcher.IsDispatchRequired)
        {
            _ = Dispatcher.Dispatch(UpdateEditors);
            return;
        }

        UpdateEditors();
    }

    /// <summary>Queues refreshes until the dispatcher has finished with the current change of an editor. This covers
    /// handlers that the app adds to an editor, which run after this view's handler.</summary>
    private void HoldRefreshes()
    {
        _state = _state with { Editing = true };
        _ = Dispatcher.Dispatch(EndEdit);
    }

    /// <summary>Allows refreshes to run at once again.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void EndEdit() => _state = _state with { Editing = false };

    /// <summary>Applies edited text.</summary>
    /// <param name="sender">The entry.</param>
    /// <param name="args">The new text.</param>
    private void EditorChanged(object? sender, TextChangedEventArgs args)
    {
        if (_state.UpdatingEditors || ViewModel is not { } model)
        {
            return;
        }

        HoldRefreshes();
        if (ReferenceEquals(sender, ItemNameTextBox))
        {
            model.ItemName = ItemNameTextBox.Text;
        }
        else if (ChartInputValidation.IsLineWidth(LineWidthNumberBox.Text, CultureInfo.CurrentCulture))
        {
            // The numeric keyboard types the decimal separator of the user's culture.
            model.LineWidth = double.Parse(LineWidthNumberBox.Text, CultureInfo.CurrentCulture);
        }
    }

    /// <summary>Applies an edited selection.</summary>
    /// <param name="sender">The picker.</param>
    /// <param name="args">The selection event.</param>
    private void SelectionChanged(object? sender, EventArgs args)
    {
        if (_state.UpdatingEditors || ViewModel is not { } model)
        {
            return;
        }

        HoldRefreshes();
        if (ReferenceEquals(sender, ColorsComboBox))
        {
            model.LineColor = ColorsComboBox.SelectedItem as string;
        }
        else
        {
            model.ItemVisibility = VisibilityComboBox.SelectedItem as string;
        }
    }

    /// <summary>Refreshes model changes.</summary>
    /// <param name="sender">The model.</param>
    /// <param name="args">The property event.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ModelChanged(object? sender, PropertyChangedEventArgs args) => RefreshEditors();

    /// <summary>Refreshes available choices.</summary>
    /// <param name="sender">The collection.</param>
    /// <param name="args">The collection event.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ChoicesChanged(object? sender, NotifyCollectionChangedEventArgs args) => RefreshEditors();

    /// <summary>The values that change while the object is in use.</summary>
    private readonly record struct RightPropertiesViewState
    {
        /// <summary>Gets stores the observed model.</summary>
        public RightPropertiesViewModel? ObservedModel { get; init; }

        /// <summary>Gets prevents synchronization loops.</summary>
        public bool UpdatingEditors { get; init; }

        /// <summary>Gets set from a change in an editor until the dispatcher has finished with it.</summary>
        public bool Editing { get; init; }
    }
}
