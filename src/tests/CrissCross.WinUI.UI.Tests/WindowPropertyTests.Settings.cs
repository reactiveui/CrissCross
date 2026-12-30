// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Window = CrissCross.Reactive.WinUI.UI.Controls.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Window = CrissCross.WinUI.UI.Controls.Window;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <c>Window</c>.</summary>
public sealed partial class WindowPropertyTests
{
    /// <summary>Verifies Title keeps each value it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Title_KeepsEachValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new Window(),
            UiValues.Text,
            static (owner, value) => owner.Title = value,
            static owner => owner.Title)).IsTrue();
}
