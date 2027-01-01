// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Keeps the columns of a grid view inside their width limits before the rows are laid out.</summary>
internal static class GridViewColumnWidths
{
    /// <summary>Holds the desired width of each column of this library between its smallest and largest width.</summary>
    /// <param name="columns">The columns of a row or header presenter. Columns of other types are left as they are.</param>
    internal static void Update(IList<System.Windows.Controls.GridViewColumn>? columns)
    {
        if (columns is null)
        {
            return;
        }

        // Every row runs this on each measure and arrange, so it is indexed to leave no enumerator behind.
        for (var index = 0; index < columns.Count; index++)
        {
            if (columns[index] is GridViewColumn column)
            {
                column.UpdateDesiredWidth();
            }
        }
    }
}
