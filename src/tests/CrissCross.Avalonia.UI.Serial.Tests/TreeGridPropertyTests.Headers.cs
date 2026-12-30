// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Library = CrissCross.Reactive.Avalonia.UI.Controls.TreeGrid;
#else
using CrissCross.Avalonia.UI.Controls;
using Library = CrissCross.Avalonia.UI.Controls.TreeGrid;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>TreeGrid</c>.</summary>
public sealed partial class TreeGridPropertyTests
{
    /// <summary>The most headers tried.</summary>
    private const int MostHeaders = 6;

    /// <summary>Checks each header added is kept and new content reaches the grid.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_TakesNewHeaders() =>
        await Assert.That(static () => Gen.Int[1, MostHeaders].Sample(
            static count =>
            {
                ProbeGrid grid = new();
                for (var i = 0; i < count; i++)
                {
                    grid.Headers.Add(i);
                }

                return grid.Changes >= 1 && grid.Headers.Count == count;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>A grid which counts its property changes.</summary>
    [System.Diagnostics.DebuggerDisplay("ProbeGrid: {Changes}")]
    private sealed class ProbeGrid : Library
    {
        /// <summary>Gets how often a property changed.</summary>
        internal int Changes { get; private set; }

        /// <inheritdoc/>
        protected override void OnPropertyChanged(global::Avalonia.AvaloniaPropertyChangedEventArgs change)
        {
            Changes++;
            base.OnPropertyChanged(change);
        }
    }
}
