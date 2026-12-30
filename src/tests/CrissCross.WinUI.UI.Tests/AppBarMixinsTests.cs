// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>AppBarMixins</c>. The listeners are kept for the whole app, so these tests run one at a time.</summary>
public sealed class AppBarMixinsTests
{
    /// <summary>Every extension method refuses a missing bar.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Extensions_RefuseAMissingBar()
    {
        IControlAppBar control = null!;
        IHaveAppBar owner = null!;
        Action[] calls =
        [
            () => _ = control.AppBarLeft(),
            () => _ = control.AppBarRight(),
            () => _ = control.NavBar(),
            () => _ = control.NavBarLeft(),
            () => _ = control.MainMenu(),
            () => control.ShowAppBar(),
            () => control.ShowAppBar(true),
            () => control.HideAppBar(),
            () => control.AppBarIsSticky(true),
            () => _ = control.AppBarIsSticky(),
            () => owner.AppBarIsStickyListener(static () => true, static _ => { }),
            () => owner.AppBarLeftListener(static () => []),
            () => owner.AppBarRightListener(static () => []),
            () => owner.NavBarLeftListener(static () => []),
            () => owner.NavBarListener(static () => []),
            () => owner.MainMenuListener(static () => []),
            () => owner.ShowAppBarListener(static _ => { }),
            () => owner.HideAppBarListener(static () => { }),
            () => owner.StopAppBarListeners(),
        ];

        foreach (var call in calls)
        {
            await Assert.That(call).Throws<ArgumentNullException>();
        }
    }
}
