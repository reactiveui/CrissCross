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

/// <summary>Properties of <see cref="ListViewOperations"/>.</summary>
public sealed class ListViewOperationsPropertyTests
{
    /// <summary>The view state is the column view exactly when there is a view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetViewState_FollowsWhetherThereIsAView() =>
        await Assert.That(static () => Gen.String.Null().Sample(static view =>
            (ListViewOperations.GetViewState(view) == ListViewViewState.GridView) == (view is not null)))
            .ThrowsNothing();
}
