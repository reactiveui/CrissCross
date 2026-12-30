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
public sealed partial class AppBarMixinsTests
{
    /// <summary>Every command of a bar reaches its listener until it stops listening.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Listeners_ReceiveTheCommandsUntilTheyStop()
    {
        var bar = new Bar();
        ObservableCollection<FrameworkElement> appLeft = [];
        ObservableCollection<FrameworkElement> appRight = [];
        ObservableCollection<FrameworkElement> navLeft = [];
        ObservableCollection<FrameworkElement> nav = [];
        ObservableCollection<FrameworkElement> menu = [];
        List<bool> shown = [];
        var hidden = 0;
        var sticky = false;
        IControlAppBar control = bar;

        bar.AppBarIsStickyListener(() => sticky, value => sticky = value);
        bar.AppBarLeftListener(() => appLeft);
        bar.AppBarRightListener(() => appRight);
        bar.NavBarLeftListener(() => navLeft);
        bar.NavBarListener(() => nav);
        bar.MainMenuListener(() => menu);
        bar.ShowAppBarListener(shown.Add);
        bar.HideAppBarListener(() => hidden++);

        control.AppBarIsSticky(true);
        control.ShowAppBar(true);
        control.ShowAppBar();
        control.HideAppBar();

        await Assert.That(control.AppBarIsSticky()).IsTrue();
        await Assert.That(string.Join(',', shown)).IsEqualTo("True,False");
        await Assert.That(hidden).IsEqualTo(1);
        await Assert.That(control.AppBarLeft()).IsSameReferenceAs(appLeft);
        await Assert.That(control.AppBarRight()).IsSameReferenceAs(appRight);
        await Assert.That(control.NavBarLeft()).IsSameReferenceAs(navLeft);
        await Assert.That(control.NavBar()).IsSameReferenceAs(nav);
        await Assert.That(control.MainMenu()).IsSameReferenceAs(menu);

        bar.StopAppBarListeners();

        await Assert.That(control.AppBarLeft()).IsNull();
        await Assert.That(control.AppBarRight()).IsNull();
        await Assert.That(control.NavBarLeft()).IsNull();
        await Assert.That(control.NavBar()).IsNull();
        await Assert.That(control.MainMenu()).IsNull();
        await Assert.That(control.AppBarIsSticky()).IsNull();
    }

    /// <summary>A bar that leaves a plain window gives up its listeners, and registers them again when it returns.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task UnloadedBar_ReleasesCommandsUntilItLoadsAgain()
    {
        var released = false;
        var restored = false;
        var control = new Bar();
        var bar = new AppBar();
        var host = new Microsoft.UI.Xaml.Controls.Grid();
        host.Children.Add(bar);
        await TestWindow.Show(host, async () =>
        {
            _ = await TestWindow.WaitUntil(() => ReferenceEquals(control.AppBarLeft(), bar.AppBarLeft));
            _ = host.Children.Remove(bar);
            released = await TestWindow.WaitUntil(() => control.AppBarLeft() is null);
            host.Children.Add(bar);
            restored = await TestWindow.WaitUntil(() => ReferenceEquals(control.AppBarLeft(), bar.AppBarLeft));
        });

        await Assert.That(released).IsTrue();
        await Assert.That(restored).IsTrue();
    }

    /// <summary>A view model that both has and controls an app bar.</summary>
    private sealed class Bar : IHaveAppBar
    {
        /// <inheritdoc />
        public bool AppBarIsSticky => false;
    }
}
