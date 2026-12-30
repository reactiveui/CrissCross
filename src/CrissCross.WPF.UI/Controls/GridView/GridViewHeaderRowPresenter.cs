// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Lays out grid column headers after applying width limits to CrissCross columns.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public class GridViewHeaderRowPresenter : System.Windows.Controls.GridViewHeaderRowPresenter
{
    /// <summary>Positions the headers after limiting the widths of CrissCross columns.</summary>
    /// <param name="arrangeSize">The area that is available for the column header row.</param>
    /// <returns>The final size of the column header row.</returns>
    protected override Size ArrangeOverride(Size arrangeSize)
    {
        GridViewColumnWidths.Update(Columns);
        return base.ArrangeOverride(arrangeSize);
    }

    /// <summary>Measures the headers after limiting the widths of CrissCross columns.</summary>
    /// <param name="constraint">The amount of area that is available to display the column header row.</param>
    /// <returns>The size the header row needs.</returns>
    protected override Size MeasureOverride(Size constraint)
    {
        GridViewColumnWidths.Update(Columns);
        return base.MeasureOverride(constraint);
    }
}
