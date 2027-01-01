// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation.Collections;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>
/// Shows selectable items that wrap into rows or columns. Containers exist only for the items near the visible area.
/// <para>In order to work properly all items must have the same size.</para>
/// </summary>
[DebuggerDisplay("{GetType().Name,nq}, {Items.Count,nq} items")]
public partial class VirtualizingGridView : Microsoft.UI.Xaml.Controls.ListView, IColumnViewList, IDisposable
{
    /// <summary>Property for <see cref="Orientation"/>.</summary>
    public static readonly DependencyProperty OrientationProperty = DependencyProperty.Register(
        nameof(Orientation),
        typeof(Orientation),
        typeof(VirtualizingGridView),
        new(Orientation.Vertical, OnOrientationPropertyChanged));

    /// <summary>Property for <see cref="SpacingMode"/>.</summary>
    public static readonly DependencyProperty SpacingModeProperty = DependencyProperty.Register(
        nameof(SpacingMode),
        typeof(SpacingMode),
        typeof(VirtualizingGridView),
        new(SpacingMode.Uniform, OnPanelPropertyChanged));

    /// <summary>Property for <see cref="StretchItems"/>.</summary>
    public static readonly DependencyProperty StretchItemsProperty = DependencyProperty.Register(
        nameof(StretchItems),
        typeof(bool),
        typeof(VirtualizingGridView),
        new(false, OnPanelPropertyChanged));

    /// <summary>Dependency property backing <see cref="ViewState"/>.</summary>
    public static readonly DependencyProperty ViewStateProperty = DependencyProperty.Register(
        nameof(ViewState),
        typeof(ListViewViewState),
        typeof(VirtualizingGridView),
        new(ListViewViewState.Default, OnViewStatePropertyChanged));

    /// <summary>Dependency property backing <see cref="View"/>.</summary>
    public static readonly DependencyProperty ViewProperty = DependencyProperty.Register(
        nameof(View),
        typeof(GridView),
        typeof(VirtualizingGridView),
        new(null, OnViewPropertyChanged));

    /// <summary>Dependency property backing <see cref="GridViewTemplate"/>.</summary>
    public static readonly DependencyProperty GridViewTemplateProperty = DependencyProperty.Register(
        nameof(GridViewTemplate),
        typeof(ControlTemplate),
        typeof(VirtualizingGridView),
        new(null, static (d, _) => ((VirtualizingGridView)d).ApplyViewTemplate()));

    /// <summary>The number of pages that are kept around the visible area.</summary>
    private const double CachePages = 1D;

    /// <summary>The width taken off each cell against rounding errors.</summary>
    private const double CellSlack = 0.01;

    /// <summary>The name of the scroll viewer in the template.</summary>
    private const string PartScrollViewer = nameof(ScrollViewer);

    /// <summary>The name of the header row in the template.</summary>
    private const string PartHeaderRow = "PART_HeaderRow";

    /// <summary>The values that change.</summary>
    private VirtualizingGridViewState _state = new() { ItemSize = Size.Empty };

    /// <summary>The template parts of the column view.</summary>
    private ListViewState _listState;

    /// <summary>Prevents cleanup from running more than once.</summary>
    private int _disposed;

    /// <summary>Initializes a new instance of the <see cref="VirtualizingGridView"/> class.</summary>
    public VirtualizingGridView()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(VirtualizingGridView));
        SizeChanged += OnSizeChanged;
        IsEnabledChanged += OnIsEnabledChanged;
    }

    /// <summary>Occurs when the user clicks a column header. The sender is the <see cref="GridViewColumnHeader"/>.</summary>
    public event EventHandler<RoutedEventArgs>? ColumnHeaderClick;

    /// <summary>Gets or sets the direction in which the rows follow each other. The default value is Vertical.</summary>
    /// <remarks>A change also turns scrolling on in the new direction and off in the other one.</remarks>
    public Orientation Orientation
    {
        get => (Orientation)GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    /// <summary>Gets or sets the spacing mode used when arranging the items. The default value is Uniform.</summary>
    public SpacingMode SpacingMode
    {
        get => (SpacingMode)GetValue(SpacingModeProperty);
        set => SetValue(SpacingModeProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the items grow to fill the remaining space of a row.</summary>
    /// <remarks>
    /// The MaxWidth and MaxHeight properties of the ItemContainerStyle can be used to limit the stretching.
    /// In this case the use of the remaining space will be determined by the SpacingMode property.
    /// </remarks>
    public bool StretchItems
    {
        get => (bool)GetValue(StretchItemsProperty);
        set => SetValue(StretchItemsProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets how the items are shown. A new <see cref="View"/> also sets this value.</summary>
    public ListViewViewState ViewState
    {
        get => (ListViewViewState)GetValue(ViewStateProperty);
        set => SetValue(ViewStateProperty, value);
    }

    /// <summary>Gets or sets the columns to show, or <c>null</c> to show each item with the item template.</summary>
    public GridView? View
    {
        get => (GridView?)GetValue(ViewProperty);
        set => SetValue(ViewProperty, value);
    }

    /// <summary>Gets or sets the template used while the items are shown in columns.</summary>
    public ControlTemplate? GridViewTemplate
    {
        get => (ControlTemplate?)GetValue(GridViewTemplateProperty);
        set => SetValue(GridViewTemplateProperty, value);
    }

    /// <summary>Stops following the template parts.</summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Calculates the cell of an item together with the space around it.</summary>
    /// <param name="mode">How the unused space is distributed.</param>
    /// <param name="stretch">Whether the items grow.</param>
    /// <param name="rowWidth">The length of a row.</param>
    /// <param name="itemWidth">The natural length of an item along the row.</param>
    /// <param name="maximum">The largest length of an item.</param>
    /// <returns>The length of a cell, and the margin at both ends of a row. The margin can be negative.</returns>
    internal static GridSlot GetSlot(SpacingMode mode, bool stretch, double rowWidth, double itemWidth, double maximum)
    {
        const double half = 0.5;
        var perRow = WrapMetrics.GetItemsPerRow(rowWidth, itemWidth, 1);
        var width = stretch ? WrapMetrics.GetStretchedWidth(rowWidth, itemWidth, perRow, maximum) : itemWidth;
        var (inner, outer) = WrapRows.Spacing(mode, rowWidth, width, perRow);

        // Each cell holds half of the space on both sides of its item. The slack keeps rounding from moving an item to the next row.
        return new(Math.Max(0D, width + inner - CellSlack), outer - (inner * half));
    }

    /// <summary>Applies the orientation, the spacing and the item size to the items panel.</summary>
    protected virtual void InitializeItemsPanel()
    {
        if (ItemsPanelRoot is not ItemsWrapGrid panel)
        {
            return;
        }

        _state = _state with { Panel = panel };
        panel.CacheLength = CachePages;
        panel.Orientation = Orientation == Orientation.Vertical ? Orientation.Horizontal : Orientation.Vertical;
        if (_state.ItemSize.IsEmpty || ActualWidth <= 0D || ActualHeight <= 0D)
        {
            return;
        }

        if (Orientation == Orientation.Vertical)
        {
            ArrangeRows(panel);
            return;
        }

        ArrangeColumns(panel);
    }

    /// <summary>Lets a derived grid respond when the view state changes.</summary>
    /// <param name="e">The old and new view states.</param>
    protected virtual void OnViewStateChanged(DependencyPropertyChangedEventArgs e)
    {
    }

    /// <summary>Stops following the template parts when the grid is explicitly disposed.</summary>
    /// <param name="disposing">True to detach the event handlers.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0 || !disposing)
        {
            return;
        }

        IsEnabledChanged -= OnIsEnabledChanged;
        _listState = ListViewOperations.Detach(_listState, OnHeaderClick);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _listState = ListViewOperations.Detach(_listState, OnHeaderClick);
        _listState = ListViewOperations.Attach(
            GetTemplateChild(PartScrollViewer) as ScrollViewer,
            GetTemplateChild(PartHeaderRow) as GridViewHeaderRowPresenter,
            OnHeaderClick,
            OnHorizontalOffsetChanged);
        ListViewOperations.UpdateHeaderRow(_listState, View);
        UpdateEnabledState();
    }

    /// <summary>Creates the themed container of an item.</summary>
    /// <returns>The container.</returns>
    protected override DependencyObject GetContainerForItemOverride() => new ListViewItem();

    /// <summary>Takes the size of the first new container as the size of all items.</summary>
    /// <param name="element">The container.</param>
    /// <param name="item">The item to show.</param>
    protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
    {
        base.PrepareContainerForItemOverride(element, item);
        ListViewOperations.UpdateContainer(element, View, ViewState);
        if (_state.FirstContainer is not null || element is not FrameworkElement container)
        {
            return;
        }

        _state = _state with { FirstContainer = container };
        container.SizeChanged += OnContainerSizeChanged;
    }

    /// <summary>Measures the items again after all of them were replaced.</summary>
    /// <param name="e">The change data.</param>
    protected override void OnItemsChanged(object e)
    {
        base.OnItemsChanged(e);
        if (e is not IVectorChangedEventArgs { CollectionChange: CollectionChange.Reset })
        {
            return;
        }

        ResetItemSize();
    }

    /// <summary>Measures the items again with the new template.</summary>
    /// <param name="oldItemTemplate">The previous template.</param>
    /// <param name="newItemTemplate">The new template.</param>
    protected override void OnItemTemplateChanged(DataTemplate oldItemTemplate, DataTemplate newItemTemplate)
    {
        base.OnItemTemplateChanged(oldItemTemplate, newItemTemplate);
        ResetItemSize();
    }

    /// <summary>Applies the new orientation to the panel and to the scroll viewer.</summary>
    /// <param name="d">The view.</param>
    /// <param name="e">The change data.</param>
    private static void OnOrientationPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var isVertical = (Orientation)e.NewValue == Orientation.Vertical;
        ScrollViewer.SetVerticalScrollMode(d, isVertical ? ScrollMode.Auto : ScrollMode.Disabled);
        ScrollViewer.SetVerticalScrollBarVisibility(d, isVertical ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled);
        ScrollViewer.SetHorizontalScrollMode(d, isVertical ? ScrollMode.Disabled : ScrollMode.Auto);
        ScrollViewer.SetHorizontalScrollBarVisibility(d, isVertical ? ScrollBarVisibility.Disabled : ScrollBarVisibility.Auto);
        ((VirtualizingGridView)d).InitializeItemsPanel();
    }

    /// <summary>Applies a changed layout setting.</summary>
    /// <param name="d">The view.</param>
    /// <param name="e">The change data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnPanelPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((VirtualizingGridView)d).InitializeItemsPanel();

    /// <summary>Applies a new view state to the grid and its items.</summary>
    /// <param name="d">The grid whose view state changed.</param>
    /// <param name="e">The change data.</param>
    private static void OnViewStatePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var grid = (VirtualizingGridView)d;
        grid.ApplyViewTemplate();
        ListViewOperations.UpdateContainers(grid.ItemsPanelRoot, grid.View, grid.ViewState);
        grid.OnViewStateChanged(e);
    }

    /// <summary>Shows the new view and selects the view state that fits it.</summary>
    /// <param name="d">The grid whose view changed.</param>
    /// <param name="e">The change data.</param>
    private static void OnViewPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var grid = (VirtualizingGridView)d;
        grid.ViewState = ListViewOperations.GetViewState(e.NewValue);
        ListViewOperations.UpdateHeaderRow(grid._listState, grid.View);
        ListViewOperations.UpdateContainers(grid.ItemsPanelRoot, grid.View, grid.ViewState);
    }

    /// <summary>Sizes the cells of rows, and centers the rows.</summary>
    /// <param name="panel">The items panel.</param>
    private void ArrangeRows(ItemsWrapGrid panel)
    {
        var length = ActualWidth - Padding.Left - Padding.Right;

        // The item size is known only while there is a first container.
        var maximum = _state.FirstContainer!.MaxWidth;
        var (slot, margin) = GetSlot(SpacingMode, StretchItems, length, _state.ItemSize.Width, maximum);
        panel.ItemWidth = slot;
        panel.ItemHeight = _state.ItemSize.Height;
        panel.Margin = new(margin, 0D, margin, 0D);
    }

    /// <summary>Sizes the cells of columns, and centers the columns.</summary>
    /// <param name="panel">The items panel.</param>
    private void ArrangeColumns(ItemsWrapGrid panel)
    {
        var length = ActualHeight - Padding.Top - Padding.Bottom;
        var maximum = _state.FirstContainer!.MaxHeight;
        var (slot, margin) = GetSlot(SpacingMode, StretchItems, length, _state.ItemSize.Height, maximum);
        panel.ItemWidth = _state.ItemSize.Width;
        panel.ItemHeight = slot;
        panel.Margin = new(0D, margin, 0D, margin);
    }

    /// <summary>Lays the items out again for the new size.</summary>
    /// <param name="sender">The view.</param>
    /// <param name="e">The size data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnSizeChanged(object sender, SizeChangedEventArgs e) => InitializeItemsPanel();

    /// <summary>Keeps the size of the first container once it is measured.</summary>
    /// <param name="sender">The container.</param>
    /// <param name="e">The size data.</param>
    private void OnContainerSizeChanged(object sender, SizeChangedEventArgs e)
    {
        var container = (FrameworkElement)sender;
        container.SizeChanged -= OnContainerSizeChanged;
        _state = _state with { ItemSize = container.DesiredSize };
        InitializeItemsPanel();
    }

    /// <summary>Forgets the item size so that the next container is measured.</summary>
    private void ResetItemSize()
    {
        _state.FirstContainer?.SizeChanged -= OnContainerSizeChanged;
        _state = _state with { FirstContainer = null, ItemSize = Size.Empty };

        // ItemsPanelRoot is null while the list reports that all items went, so the panel sized before is used then.
        if ((ItemsPanelRoot as ItemsWrapGrid ?? _state.Panel) is not { } panel)
        {
            return;
        }

        panel.ItemWidth = double.NaN;
        panel.ItemHeight = double.NaN;
    }

    /// <summary>Applies the template that fits the view state.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ApplyViewTemplate() => ListViewOperations.ApplyViewTemplate(this, ViewState, GridViewTemplate);

    /// <summary>Shows whether the grid is enabled.</summary>
    private void UpdateEnabledState() =>
        _ = VisualStateManager.GoToState(this, InputStates.GetEnabledState(IsEnabled, "Enabled"), false);

    /// <summary>Shows a change of the enabled state.</summary>
    /// <param name="sender">The grid.</param>
    /// <param name="e">The change data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnIsEnabledChanged(object sender, DependencyPropertyChangedEventArgs e) => UpdateEnabledState();

    /// <summary>Moves the headers sideways together with the rows.</summary>
    /// <param name="sender">The scroll viewer.</param>
    /// <param name="property">The property that changed.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnHorizontalOffsetChanged(DependencyObject sender, DependencyProperty property) =>
        _listState.HeaderRow?.HorizontalOffset = ((ScrollViewer)sender).HorizontalOffset;

    /// <summary>Reports a click on a column header.</summary>
    /// <param name="sender">The header.</param>
    /// <param name="e">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnHeaderClick(object? sender, RoutedEventArgs e) => ColumnHeaderClick?.Invoke(sender, e);
}
