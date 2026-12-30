// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>GridViewColumn</c>.</summary>
public sealed partial class GridViewColumnPropertyTests
{
    /// <summary>Each change of the least and most width is reported once to its hook.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnMinWidthChangedAndOnMaxWidthChanged_ReportEachChange() =>
        await Assert.That(await UiProperty.Sample(
            static () => new WidthProbe(),
            Gen.Select(Gen.Int[0, 500], Gen.Int[500, 1000], Drawn.Of),
            static (column, input) =>
            {
                var (least, most) = input;
                var leastChanges = column.LeastChanges + ((int)column.MinWidth == least ? 0 : 1);
                var mostChanges = column.MostChanges + (column.MaxWidth <= int.MaxValue && (int)column.MaxWidth == most ? 0 : 1);
                column.MinWidth = least;
                column.MaxWidth = most;
                return column.LeastChanges == leastChanges && column.MostChanges == mostChanges;
            })).IsTrue();

    /// <summary>Counts the hooks.</summary>
    private sealed class WidthProbe : GridViewColumn
    {
        /// <summary>Gets the changes of the least width.</summary>
        internal int LeastChanges { get; private set; }

        /// <summary>Gets the changes of the most width.</summary>
        internal int MostChanges { get; private set; }

        /// <inheritdoc/>
        protected override void OnMinWidthChanged(Microsoft.UI.Xaml.DependencyPropertyChangedEventArgs e)
        {
            LeastChanges++;
            base.OnMinWidthChanged(e);
        }

        /// <inheritdoc/>
        protected override void OnMaxWidthChanged(Microsoft.UI.Xaml.DependencyPropertyChangedEventArgs e)
        {
            MostChanges++;
            base.OnMaxWidthChanged(e);
        }
    }
}
