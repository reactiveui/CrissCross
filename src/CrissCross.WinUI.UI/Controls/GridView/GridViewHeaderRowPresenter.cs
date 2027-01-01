// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Lays out the column headers and lets the user drag them to another place.</summary>
[DebuggerDisplay("HorizontalOffset = {HorizontalOffset}")]
public partial class GridViewHeaderRowPresenter : Panel, IGridViewRowHost
{
    /// <summary>Property for <see cref="View"/>.</summary>
    public static readonly DependencyProperty ViewProperty = DependencyProperty.Register(
        nameof(View),
        typeof(GridView),
        typeof(GridViewHeaderRowPresenter),
        new(null, static (d, _) => GridViewCells.Restart((GridViewHeaderRowPresenter)d)));

    /// <summary>Identifies the <see cref="IndicatorTemplate"/> dependency property.</summary>
    public static readonly DependencyProperty IndicatorTemplateProperty = DependencyProperty.Register(
        nameof(IndicatorTemplate),
        typeof(ControlTemplate),
        typeof(GridViewHeaderRowPresenter),
        new(null, static (d, e) => ((GridViewHeaderRowPresenter)d)._indicator.Template = (ControlTemplate?)e.NewValue));

    /// <summary>Identifies the <see cref="HorizontalOffset"/> dependency property.</summary>
    public static readonly DependencyProperty HorizontalOffsetProperty = DependencyProperty.Register(
        nameof(HorizontalOffset),
        typeof(double),
        typeof(GridViewHeaderRowPresenter),
        new(0D, static (d, _) => ((UIElement)d).InvalidateArrange()));

    /// <summary>The width reserved for the drop indicator.</summary>
    private const double IndicatorWidth = 3D;

    /// <summary>The header after the last column.</summary>
    private readonly GridViewColumnHeader _paddingHeader = new() { Role = GridViewColumnHeaderRole.Padding, IsHitTestVisible = false, IsTabStop = false };

    /// <summary>Shows where a dragged column would be dropped.</summary>
    private readonly ContentControl _indicator = new() { IsTabStop = false, IsHitTestVisible = false, Visibility = Visibility.Collapsed };

    /// <summary>What the row observes.</summary>
    private GridViewCellsState _cells;

    /// <summary>The values that change.</summary>
    private GridViewHeaderRowPresenterState _state = new() { Widths = [] };

    /// <summary>Initializes a new instance of the <see cref="GridViewHeaderRowPresenter"/> class.</summary>
    public GridViewHeaderRowPresenter()
    {
        Loaded += static (sender, _) => GridViewCells.Resume((GridViewHeaderRowPresenter)sender);
        Unloaded += UnloadedEvents.Create<GridViewHeaderRowPresenter>(GridViewCells.StopObserving);
    }

    /// <summary>Occurs when the user clicks a header. The sender is the <see cref="GridViewColumnHeader"/>.</summary>
    public event EventHandler<RoutedEventArgs>? HeaderClick;

    /// <inheritdoc/>
    public GridView? View
    {
        get => (GridView?)GetValue(ViewProperty);
        set => SetValue(ViewProperty, value);
    }

    /// <inheritdoc/>
    public GridViewColumnCollection? Columns => View?.Columns;

    /// <summary>Gets or sets the template of the mark that shows where a dragged column would be dropped.</summary>
    public ControlTemplate? IndicatorTemplate
    {
        get => (ControlTemplate?)GetValue(IndicatorTemplateProperty);
        set => SetValue(IndicatorTemplateProperty, value);
    }

    /// <summary>Gets or sets how far the rows are scrolled to the side.</summary>
    public double HorizontalOffset
    {
        get => (double)GetValue(HorizontalOffsetProperty);
        set => SetValue(HorizontalOffsetProperty, value);
    }

    /// <inheritdoc/>
    ref GridViewCellsState IGridViewRowHost.CellsState => ref _cells;

    /// <summary>Copies the current column widths.</summary>
    /// <param name="columns">The columns, or <see langword="null"/> when there are none.</param>
    /// <param name="buffer">The array of the last copy, which is filled again when the number of columns is the same.</param>
    /// <returns>The widths in display order.</returns>
    internal static double[] CopyWidths(IList<GridViewColumn>? columns, double[] buffer)
    {
        if (columns is not { Count: > 0 })
        {
            return [];
        }

        var widths = buffer.Length == columns.Count ? buffer : new double[columns.Count];
        for (var i = 0; i < widths.Length; i++)
        {
            widths[i] = columns[i].ActualWidth;
        }

        return widths;
    }

    /// <summary>Lifts a header to drag it.</summary>
    /// <param name="presenter">The header row.</param>
    /// <param name="header">The header.</param>
    /// <returns>Whether the header can be dragged.</returns>
    internal static bool StartDrag(GridViewHeaderRowPresenter presenter, GridViewColumnHeader header)
    {
        if (!GridViewHeaderDrag.Lift(header))
        {
            return false;
        }

        var gapIndex = presenter.Columns?.IndexOf(header.Column!) ?? 0;
        presenter._state = presenter._state with { GapIndex = gapIndex };
        return true;
    }

    /// <summary>Slides a lifted header and shows where it would drop.</summary>
    /// <param name="presenter">The header row.</param>
    /// <param name="header">The header.</param>
    /// <param name="translation">How far the header has moved sideways.</param>
    /// <param name="position">The position of the pointer within the header.</param>
    /// <returns>Whether the movement was used.</returns>
    internal static bool MoveDrag(GridViewHeaderRowPresenter presenter, GridViewColumnHeader header, double translation, Point position)
    {
        if (!GridViewHeaderDrag.Slide(header, translation))
        {
            return false;
        }

        var pointer = header.TransformToVisual(presenter).TransformPoint(position);
        var gapIndex = GridViewLayout.GetGapIndex(presenter.GetWidths(), pointer.X + presenter.HorizontalOffset);
        presenter._state = presenter._state with { GapIndex = gapIndex };
        presenter._indicator.Visibility = Visibility.Visible;
        presenter.InvalidateArrange();
        return true;
    }

    /// <summary>Puts a lifted header down and moves its column to the gap.</summary>
    /// <param name="presenter">The header row.</param>
    /// <param name="header">The header.</param>
    /// <returns>Whether a header was lifted.</returns>
    internal static bool EndDrag(GridViewHeaderRowPresenter presenter, GridViewColumnHeader header)
    {
        if (GridViewHeaderDrag.PutDown(header) is not { } column)
        {
            return false;
        }

        presenter._indicator.Visibility = Visibility.Collapsed;
        GridViewHeaderDrag.MoveColumn(presenter.Columns, column, presenter._state.GapIndex);
        return true;
    }

    /// <summary>Reports a click on a header.</summary>
    /// <param name="sender">The header.</param>
    /// <param name="e">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void OnHeaderClick(object sender, RoutedEventArgs e) => HeaderClick?.Invoke(sender, e);

    /// <summary>Measures the headers after limiting the column widths.</summary>
    /// <param name="availableSize">The amount of area that is available to display the column header row.</param>
    /// <returns>The size the header row needs.</returns>
    protected override Size MeasureOverride(Size availableSize)
    {
        var size = GridViewCells.Measure(this, availableSize);
        _paddingHeader.Measure(availableSize);
        _indicator.Measure(availableSize);
        return new(Math.Min(size.Width, availableSize.Width), size.Height);
    }

    /// <summary>Positions the headers above their columns and cuts off those that are scrolled away.</summary>
    /// <param name="finalSize">The area that is available for the column header row.</param>
    /// <returns>The final size of the column header row.</returns>
    protected override Size ArrangeOverride(Size finalSize)
    {
        var right = GridViewCells.Arrange(this, finalSize, -HorizontalOffset);
        _paddingHeader.Arrange(new(right, 0D, Math.Max(0D, finalSize.Width - right), finalSize.Height));

        var gapOffset = GridViewLayout.GetGapOffset(GetWidths(), _state.GapIndex) - HorizontalOffset;
        _indicator.Arrange(new(gapOffset, 0D, IndicatorWidth, finalSize.Height));
        var bounds = new Rect(0D, 0D, finalSize.Width, finalSize.Height);
        if (Clip?.Rect != bounds)
        {
            Clip = new RectangleGeometry { Rect = bounds };
        }

        return finalSize;
    }

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    UIElement IGridViewRowHost.CreateCell(GridViewColumn column) => CreateCell(column);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IGridViewRowHost.ReleaseCell(UIElement cell) => ReleaseCell(cell);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IGridViewRowHost.AddExtraChildren() => AddExtraChildren();

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IGridViewRowHost.OnHeaderSettingsChanged(object? sender, EventArgs e) => ApplyHeaderSettings();

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IGridViewRowHost.OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) => GridViewCells.Restart(this);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IGridViewRowHost.OnColumnWidthChanged(object? sender, EventArgs e) => GridViewCells.FollowColumnWidth(this);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IGridViewRowHost.OnColumnContentChanged(object? sender, EventArgs e) => GridViewCells.Rebuild(this);

    /// <summary>Creates the header of a column.</summary>
    /// <param name="column">The column.</param>
    /// <returns>The header.</returns>
    private GridViewColumnHeader CreateCell(GridViewColumn column)
    {
        // Headers are only made for the columns of a view.
        var view = View!;
        if (column.Header is not GridViewColumnHeader header)
        {
            header = new() { Content = column.Header, ContentTemplate = column.HeaderTemplate ?? view.ColumnHeaderTemplate };
            if ((column.HeaderContainerStyle ?? view.ColumnHeaderContainerStyle) is { } style)
            {
                header.Style = style;
            }
        }

        header.Column = column;
        header.ContextFlyout = view.ColumnHeaderContextMenu;
        header.ManipulationMode = view.AllowsColumnReorder ? ManipulationModes.TranslateX : ManipulationModes.System;
        ToolTipService.SetToolTip(header, view.ColumnHeaderToolTip);
        header.Click += OnHeaderClick;
        header.ManipulationStarted += OnHeaderManipulationStarted;
        header.ManipulationDelta += OnHeaderManipulationDelta;
        header.ManipulationCompleted += OnHeaderManipulationCompleted;
        return header;
    }

    /// <summary>Adds the header after the last column and the drop indicator.</summary>
    private void AddExtraChildren()
    {
        if (View?.ColumnHeaderContainerStyle is { } style)
        {
            _paddingHeader.Style = style;
        }
        else
        {
            _paddingHeader.ClearValue(StyleProperty);
        }

        Children.Add(_paddingHeader);
        Children.Add(_indicator);
    }

    /// <summary>Builds the headers again with the new settings.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ApplyHeaderSettings() => GridViewCells.Rebuild(this);

    /// <summary>Removes the handlers of a header.</summary>
    /// <param name="cell">The header.</param>
    private void ReleaseCell(UIElement cell)
    {
        if (cell is not GridViewColumnHeader { Column: { } column } header)
        {
            return;
        }

        header.Click -= OnHeaderClick;
        header.ManipulationStarted -= OnHeaderManipulationStarted;
        header.ManipulationDelta -= OnHeaderManipulationDelta;
        header.ManipulationCompleted -= OnHeaderManipulationCompleted;
        header.Column = null;
        if (ReferenceEquals(column.Header, header))
        {
            return;
        }

        // An element in the header content can have only one parent, and the next header needs it.
        header.Content = null;
    }

    /// <summary>Copies the current column widths into the buffer of this row.</summary>
    /// <returns>The widths in display order, valid until the next call.</returns>
    private double[] GetWidths()
    {
        var widths = CopyWidths(Columns, _state.Widths);
        _state = _state with { Widths = widths };
        return widths;
    }

    /// <summary>Lifts a header from its place, unless the user drags its resize handle.</summary>
    /// <param name="sender">The header.</param>
    /// <param name="e">The manipulation data.</param>
    [ExcludeFromCodeCoverage]
    private void OnHeaderManipulationStarted(object sender, ManipulationStartedRoutedEventArgs e)
    {
        if (StartDrag(this, (GridViewColumnHeader)sender))
        {
            return;
        }

        e.Complete();
    }

    /// <summary>Moves the lifted header and shows where its column would be dropped.</summary>
    /// <param name="sender">The header.</param>
    /// <param name="e">The manipulation data.</param>
    [ExcludeFromCodeCoverage]
    private void OnHeaderManipulationDelta(object sender, ManipulationDeltaRoutedEventArgs e) =>
        e.Handled |= MoveDrag(this, (GridViewColumnHeader)sender, e.Cumulative.Translation.X, e.Position);

    /// <summary>Puts the header down and moves its column.</summary>
    /// <param name="sender">The header.</param>
    /// <param name="e">The manipulation data.</param>
    [ExcludeFromCodeCoverage]
    private void OnHeaderManipulationCompleted(object sender, ManipulationCompletedRoutedEventArgs e) =>
        e.Handled |= EndDrag(this, (GridViewColumnHeader)sender);
}
