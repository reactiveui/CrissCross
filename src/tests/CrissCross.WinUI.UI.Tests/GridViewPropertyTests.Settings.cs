// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Controls.Primitives;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using GridView = CrissCross.Reactive.WinUI.UI.Controls.GridView;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using GridView = CrissCross.WinUI.UI.Controls.GridView;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>GridView</c>.</summary>
public sealed partial class GridViewPropertyTests
{
    /// <summary>Verifies ColumnHeaderContextMenu keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColumnHeaderContextMenu_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new GridView(),
            GridView.ColumnHeaderContextMenuProperty,
            Gen.Const(static () => (FlyoutBase)new Microsoft.UI.Xaml.Controls.Flyout()).Null(),
            static (owner, value) => owner.ColumnHeaderContextMenu = value,
            static owner => owner.ColumnHeaderContextMenu)).IsTrue();
}
