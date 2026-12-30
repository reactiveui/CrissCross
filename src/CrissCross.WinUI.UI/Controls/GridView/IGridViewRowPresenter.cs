// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A row of cells with one cell for each column of a view.</summary>
public interface IGridViewRowPresenter
{
    /// <summary>Gets or sets the view whose columns the row shows.</summary>
    GridView? View { get; set; }

    /// <summary>Gets the columns of the view.</summary>
    GridViewColumnCollection? Columns { get; }
}
