// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using DataGrid =
#if REACTIVELIST_REACTIVE
    CrissCross.Reactive.WPF.UI.Controls.DataGrid;
#else
    CrissCross.WPF.UI.Controls.DataGrid;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks how <c>DataGrid</c> styles its check box columns.</summary>
public sealed partial class DataGridPropertyTests
{
    /// <summary>The number of columns added at most.</summary>
    private const int MostColumns = 4;

    /// <summary>Verifies check box columns take the grid's styles unless a column has its own.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CheckBoxColumns_TakeTheGridStyles()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Array[1, MostColumns].Sample(
                static columns =>
                {
                    var element = new Style();
                    var editing = new Style();
                    var own = new Style();
                    var grid = new DataGrid { CheckBoxColumnElementStyle = element, CheckBoxColumnEditingElementStyle = editing };
                    grid.BeginInit();
                    var added = new List<DataGridColumn>(columns.Length);
                    foreach (var (checkBox, ownElement, ownEditing) in columns)
                    {
                        DataGridBoundColumn column = checkBox ? new DataGridCheckBoxColumn() : new DataGridTextColumn();
                        if (ownElement)
                        {
                            column.ElementStyle = own;
                        }

                        if (ownEditing)
                        {
                            column.EditingElementStyle = own;
                        }

                        added.Add(column);
                    }

                    // One column is there before the grid finishes starting and the rest arrive after.
                    grid.Columns.Add(added[0]);
                    grid.EndInit();
                    for (var i = 1; i < added.Count; i++)
                    {
                        grid.Columns.Add(added[i]);
                    }

                    for (var i = 0; i < columns.Length; i++)
                    {
                        var (checkBox, ownElement, ownEditing) = columns[i];
                        var column = (DataGridBoundColumn)added[i];
                        if (checkBox && (!Uses(column.ElementStyle, ownElement, own, element) || !Uses(column.EditingElementStyle, ownEditing, own, editing)))
                        {
                            return false;
                        }
                    }

                    return true;
                },
                threads: 1);
            return true;
        }
    }

    /// <summary>Checks which style a column ended with.</summary>
    /// <param name="actual">The style of the column.</param>
    /// <param name="hasOwn">Whether the column had its own.</param>
    /// <param name="own">The style a column of its own would have.</param>
    /// <param name="grid">The style of the grid.</param>
    /// <returns>Whether the column's own style won, or the grid's applied.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static bool Uses(Style actual, bool hasOwn, Style own, Style grid) => ReferenceEquals(actual, hasOwn ? own : grid);
}
