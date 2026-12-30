// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Measures and positions a grid row after applying width limits to CrissCross columns.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public class GridViewRowPresenter : System.Windows.Controls.GridViewRowPresenter
{
    /// <summary>Positions the row cells using the column widths after applying their limits.</summary>
    /// <param name="arrangeSize">The area available for positioning the row.</param>
    /// <returns>The final size used to display the row.</returns>
    protected override Size ArrangeOverride(Size arrangeSize)
    {
        GridViewColumnWidths.Update(Columns);
        return base.ArrangeOverride(arrangeSize);
    }

    /// <summary>Measures the row content after applying the CrissCross column width limits.</summary>
    /// <param name="constraint">The available size for the row.</param>
    /// <returns>The size the row needs.</returns>
    protected override Size MeasureOverride(Size constraint)
    {
        GridViewColumnWidths.Update(Columns);
        return base.MeasureOverride(constraint);
    }
}
