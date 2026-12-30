// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the column view rules of <see cref="ListViewOperations"/>.</summary>
public sealed partial class ListViewOperationsTests
{
    /// <summary>A list without a view shows items with their template.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetViewState_WithoutAView_IsDefault() =>
        await Assert.That(ListViewOperations.GetViewState(null)).IsEqualTo(ListViewViewState.Default);

    /// <summary>A list with a view shows columns.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetViewState_WithAView_IsGridView() =>
        await Assert.That(ListViewOperations.GetViewState("view")).IsEqualTo(ListViewViewState.GridView);
}
