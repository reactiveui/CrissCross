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

/// <summary>Checks the contract of <c>IColumnViewList</c>.</summary>
public sealed class IColumnViewListPropertyTests
{
    /// <summary>A handler of the contract hears the clicks of a list, seen through the interface.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColumnHeaderClick_IsRaisedForEachListThroughTheContract() =>
        await Assert.That(await ColumnViewChecks.FollowsTheView<ListView>(new(
            static () => new ListView(),
            static (control, template) => control.GridViewTemplate = template,
            static (control, view) => control.View = view,
            static control => control.View,
            static control => control.ViewState))).IsTrue();
}
