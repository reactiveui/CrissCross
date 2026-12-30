// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>AppBar</c>.</summary>
public sealed partial class AppBarPropertyTests
{
    /// <summary>Verifies each flag field reads the same value as its property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FlagFields_ShareTheirProperties()
    {
        await Assert.That(await UiProperty.Agrees(static () => new AppBar(), AppBar.AppBarIsStickyProperty, static o => o.AppBarIsSticky)).IsTrue();
        await Assert.That(await UiProperty.Agrees(static () => new ModernWindow(), ModernWindow.AppBarIsStickyProperty, static o => o.AppBarIsSticky)).IsTrue();
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TitleBar(),
            TitleBar.IsMaximizedProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsMaximized = value,
            static owner => owner.IsMaximized)).IsTrue();
    }
}
