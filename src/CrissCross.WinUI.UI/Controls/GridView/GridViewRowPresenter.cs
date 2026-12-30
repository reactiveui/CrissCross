// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Specialized;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows one item as a row of cells and applies the width limits of each column.</summary>
[DebuggerDisplay("{Content}")]
public sealed partial class GridViewRowPresenter : Panel, IGridViewRowHost
{
    /// <summary>Property for <see cref="View"/>.</summary>
    public static readonly DependencyProperty ViewProperty = DependencyProperty.Register(
        nameof(View),
        typeof(GridView),
        typeof(GridViewRowPresenter),
        new(null, static (d, _) => GridViewCells.Restart((GridViewRowPresenter)d)));

    /// <summary>Identifies the <see cref="Content"/> dependency property.</summary>
    public static readonly DependencyProperty ContentProperty = DependencyProperty.Register(
        nameof(Content),
        typeof(object),
        typeof(GridViewRowPresenter),
        new(null, static (d, _) => ((GridViewRowPresenter)d).UpdateCells()));

    /// <summary>The horizontal space on each side of a cell.</summary>
    private const double CellMargin = 6D;

    /// <summary>What the row observes.</summary>
    private GridViewCellsState _cells;

    /// <summary>Initializes a new instance of the <see cref="GridViewRowPresenter"/> class.</summary>
    public GridViewRowPresenter()
    {
        Loaded += static (sender, _) => GridViewCells.Resume((GridViewRowPresenter)sender);
        Unloaded += UnloadedEvents.Create<GridViewRowPresenter>(GridViewCells.StopObserving);
    }

    /// <inheritdoc/>
    public GridView? View
    {
        get => (GridView?)GetValue(ViewProperty);
        set => SetValue(ViewProperty, value);
    }

    /// <inheritdoc/>
    public GridViewColumnCollection? Columns => View?.Columns;

    /// <summary>Gets or sets the item to show.</summary>
    public object? Content
    {
        get => GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    /// <inheritdoc/>
    ref GridViewCellsState IGridViewRowHost.CellsState => ref _cells;

    /// <summary>Measures the cells after applying the column width limits.</summary>
    /// <param name="availableSize">The available size for the row.</param>
    /// <returns>The size the row needs.</returns>
    protected override Size MeasureOverride(Size availableSize) => GridViewCells.Measure(this, availableSize);

    /// <summary>Positions the cells with the column widths.</summary>
    /// <param name="finalSize">The area available for positioning the row.</param>
    /// <returns>The final size used to display the row.</returns>
    protected override Size ArrangeOverride(Size finalSize)
    {
        _ = GridViewCells.Arrange(this, finalSize, 0D);
        return finalSize;
    }

    /// <summary>Shows an item in a cell.</summary>
    /// <param name="cell">The cell to update.</param>
    /// <param name="content">The item to show.</param>
    private static void UpdateCell(UIElement cell, object? content)
    {
        switch (cell)
        {
            case ContentPresenter presenter:
            {
                presenter.Content = content;
                break;
            }

            case Microsoft.UI.Xaml.Controls.TextBlock text:
            {
                text.DataContext = content;
                break;
            }

            default:
            {
                break;
            }
        }
    }

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    UIElement IGridViewRowHost.CreateCell(GridViewColumn column) => CreateCell(column);

    /// <inheritdoc/>
    void IGridViewRowHost.ReleaseCell(UIElement cell)
    {
        // A cell of a row holds no subscription.
    }

    /// <inheritdoc/>
    void IGridViewRowHost.AddExtraChildren()
    {
        // A row has one element for each column and no other.
    }

    /// <inheritdoc/>
    void IGridViewRowHost.OnHeaderSettingsChanged(object? sender, EventArgs e)
    {
        // A row shows no header.
    }

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IGridViewRowHost.OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) => GridViewCells.Restart(this);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IGridViewRowHost.OnColumnWidthChanged(object? sender, EventArgs e) => GridViewCells.FollowColumnWidth(this);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    void IGridViewRowHost.OnColumnContentChanged(object? sender, EventArgs e) => GridViewCells.Rebuild(this);

    /// <summary>Creates the element that shows a column.</summary>
    /// <param name="column">The column.</param>
    /// <returns>The element.</returns>
    private FrameworkElement CreateCell(GridViewColumn column)
    {
        FrameworkElement cell;
        if (column.DisplayMemberBinding is { } binding)
        {
            cell = new Microsoft.UI.Xaml.Controls.TextBlock { TextTrimming = TextTrimming.CharacterEllipsis };
            cell.SetBinding(Microsoft.UI.Xaml.Controls.TextBlock.TextProperty, binding);
        }
        else
        {
            cell = new ContentPresenter { ContentTemplate = column.CellTemplate, ContentTemplateSelector = column.CellTemplateSelector };
        }

        cell.Margin = new(CellMargin, 0D, CellMargin, 0D);
        cell.VerticalAlignment = VerticalAlignment.Center;
        UpdateCell(cell, Content);
        return cell;
    }

    /// <summary>Shows the current item in all cells.</summary>
    private void UpdateCells()
    {
        foreach (var cell in Children)
        {
            UpdateCell(cell, Content);
        }
    }
}
