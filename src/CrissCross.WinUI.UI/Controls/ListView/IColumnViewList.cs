// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A list that can show its items as rows of cells with column headers.</summary>
public interface IColumnViewList
{
    /// <summary>Occurs when a column header is clicked.</summary>
    event EventHandler<RoutedEventArgs>? ColumnHeaderClick;

    /// <summary>Gets or sets how the items are shown. Setting <see cref="View"/> sets this.</summary>
    ListViewViewState ViewState { get; set; }

    /// <summary>Gets or sets the view that describes the columns. A value switches the list to the column view.</summary>
    GridView? View { get; set; }

    /// <summary>Gets or sets the control template used while the column view is shown.</summary>
    ControlTemplate? GridViewTemplate { get; set; }
}
