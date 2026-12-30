// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using TreeView = CrissCross.Reactive.WinUI.UI.Controls.TreeView;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using TreeView = CrissCross.WinUI.UI.Controls.TreeView;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>TreeView</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class TreeViewPropertyTests
#else
public sealed partial class TreeViewPropertyTests
#endif
{
    /// <summary>Verifies SelectedItem keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedItem_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TreeView(),
            TreeView.SelectedItemProperty,
            ObjectValues.TreeItems,
            static (owner, value) => owner.SelectedItem = value,
            static owner => owner.SelectedItem)).IsTrue();
}
