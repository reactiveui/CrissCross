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

/// <summary>The members of a row presenter that the shared cell behaviour uses.</summary>
internal interface IGridViewRowHost : IGridViewRowPresenter
{
    /// <summary>Gets the state of the row.</summary>
    ref GridViewCellsState CellsState { get; }

    /// <summary>Gets the elements of the row.</summary>
    UIElementCollection Children { get; }

    /// <summary>Creates the element that shows a column.</summary>
    /// <param name="column">The column.</param>
    /// <returns>The element.</returns>
    UIElement CreateCell(GridViewColumn column);

    /// <summary>Releases an element that the row is about to remove.</summary>
    /// <param name="cell">The element.</param>
    void ReleaseCell(UIElement cell);

    /// <summary>Adds the elements that follow the cells.</summary>
    void AddExtraChildren();

    /// <summary>Marks the measure of the row as stale.</summary>
    void InvalidateMeasure();

    /// <summary>Marks the arrangement of the row as stale.</summary>
    void InvalidateArrange();

    /// <summary>Applies a change to the header settings of the view.</summary>
    /// <param name="sender">The view.</param>
    /// <param name="e">The event data.</param>
    void OnHeaderSettingsChanged(object? sender, EventArgs e);

    /// <summary>Follows a change to the columns of the view.</summary>
    /// <param name="sender">The columns.</param>
    /// <param name="e">The event data.</param>
    void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e);

    /// <summary>Follows a change to the width of a column.</summary>
    /// <param name="sender">The column.</param>
    /// <param name="e">The event data.</param>
    void OnColumnWidthChanged(object? sender, EventArgs e);

    /// <summary>Follows a change to what a column shows.</summary>
    /// <param name="sender">The column.</param>
    /// <param name="e">The event data.</param>
    void OnColumnContentChanged(object? sender, EventArgs e);
}
