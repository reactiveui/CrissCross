// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#else
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#endif

/// <summary>The checks of the app bar listeners that need WinUI.</summary>
public sealed class AppBarMixinsPropertyTests
{
    /// <summary>Verifies the commands reach the listeners a host registered last.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    /// <remarks>A page made again replaces the listeners of its older copy.</remarks>
    [Test]
    public async Task Listeners_RegisteredLast_ReceiveTheCommands()
    {
        var bar = new AppBarStub();
        List<bool> shown = [];
        var hidden = 0;
        var sticky = false;
        bar.ShowAppBarListener(static _ => throw new InvalidOperationException());
        bar.ShowAppBarListener(shown.Add);
        bar.HideAppBarListener(() => hidden++);
        bar.AppBarIsStickyListener(() => sticky, value => sticky = value);

        IControlAppBar control = bar;
        var holds = true;
        Gen.Bool.Sample(
            value =>
            {
                shown.Clear();
                var before = hidden;
                control.AppBarIsSticky(value);
                control.ShowAppBar(value);
                control.ShowAppBar();
                control.HideAppBar();
                holds &= control.AppBarIsSticky() == value && sticky == value
                    && shown.Count == 2 && shown[0] == value && !shown[1]
                    && hidden == before + 1;
            },
            iter: 20,
            threads: 1);

        // The listeners are global, so the next test must not find this bar still answering.
        bar.StopAppBarListeners();
        await Assert.That(holds).IsTrue();
        await Assert.That(control.AppBarIsSticky()).IsNull();
    }
}
