// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using AppBar = CrissCross.Reactive.WinUI.UI.AppBar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using AppBar = CrissCross.WinUI.UI.AppBar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>AppBar</c>.</summary>
public sealed partial class AppBarPropertyTests
{
    /// <summary>Verifies AppBarIsSticky reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AppBarIsSticky_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new AppBar(),
            AppBar.AppBarIsStickyProperty,
            static owner => owner.AppBarIsSticky)).IsTrue();
}
