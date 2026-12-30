// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using Microsoft.UI.Xaml;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using Microsoft.UI.Xaml;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>AppBarMixins</c>. The listeners are global and keep the first registration.</summary>
#if CRISSCROSS_WINUI
public sealed class AppBarMixinsPropertyTests
#else
public sealed class AppBarMixinsPropertyTests
#endif
{
    /// <summary>Verifies every extension method refuses a missing bar.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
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
        ];

        foreach (var call in calls)
        {
            await Assert.That(call).Throws<ArgumentNullException>();
        }
    }
}
