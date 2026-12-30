// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
#if REACTIVELIST_REACTIVE
using DataGrid = CrissCross.Reactive.WPF.UI.Controls.DataGrid;
#else
using DataGrid = CrissCross.WPF.UI.Controls.DataGrid;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Initialization of <c>DataGrid</c>.</summary>
public sealed partial class DataGridPropertyTests
{
    /// <summary>Columns added after initialization are styled as they arrive.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnInitialized_StylesColumnsAddedLater()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Int[1, 4].Sample(
                static count =>
                {
                    ProbedGrid grid = new();
                    grid.Initialize();
                    for (var i = 0; i < count; i++)
                    {
                        System.Windows.Controls.DataGridCheckBoxColumn column = new();
                        grid.Columns.Add(column);
                        if (System.Windows.Data.BindingOperations.GetBinding(column, System.Windows.Controls.DataGridBoundColumn.ElementStyleProperty) is null)
                        {
                            return false;
                        }
                    }

                    return true;
                },
                threads: 1,
                iter: 8);
            return true;
        }
    }

    /// <summary>A grid whose initialization the test can raise.</summary>
    private sealed class ProbedGrid : DataGrid
    {
        /// <summary>Reports initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Initialize() => OnInitialized(EventArgs.Empty);
    }
}
