// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks releasing the grid.</summary>
public sealed partial class VirtualizingGridViewPropertyTests
{
    /// <summary>Disposing more than once is harmless.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_IsRepeatable()
    {
        VirtualizingGridView grid = new();
        grid.Dispose();
        grid.Dispose();
        await Assert.That(grid.ViewState is ListViewViewState.Default).IsTrue();
    }
}
