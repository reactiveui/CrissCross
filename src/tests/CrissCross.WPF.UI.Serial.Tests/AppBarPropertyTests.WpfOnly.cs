// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>AppBar</c>.</summary>
public sealed partial class AppBarPropertyTests
{
    /// <summary>Verifies showing the app bar pins it as asked only while the bar is enabled.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AppBarIsSticky_FollowsHowTheBarWasShown()
    {
        Gen.Select(UiValues.Flag, UiValues.Flag, UiValues.Flag, UiValues.Flag, Drawn.Of).Sample(static (enabled, sticky, shown, before) =>
        {
            var next = AppBarInput.Show(new(shown, before), enabled, sticky, null, null);
            return next == new AppBarPosition(shown, enabled ? sticky : before);
        });
        await Task.CompletedTask;
    }

    /// <summary>A disabled app bar is not marked as staying open.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WriteSticky_MarksOnlyAnEnabledBar()
    {
        var bar = new AppBar { AppBarEnabled = false };
        AppBar.WriteSticky(bar, true);
        var disabled = bar.AppBarIsSticky;
        bar.AppBarEnabled = true;
        AppBar.WriteSticky(bar, true);
        await Assert.That(!disabled && bar.AppBarIsSticky).IsTrue();
    }
}
