// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Headless;
using Avalonia.Input;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>AppBar</c>.</summary>
public sealed partial class AppBarPropertyTests
{
    /// <summary>Checks the bar opens and closes on request, and stays closed while it is turned off.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ShowAppBarAndHideAppBar_FollowWhetherTheBarIsEnabled() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (enabled, sticky) =>
            {
                AppBar bar = new() { AppBarEnabled = enabled };
                bar.ShowAppBar(sticky);
                var shown = bar.IsOpen == enabled && bar.AppBarIsSticky == (enabled && sticky);
                bar.HideAppBar();
                var hidden = !bar.IsOpen;
                bar.ShowAppBar();
                return shown && hidden && bar.IsOpen == enabled && !(enabled && bar.AppBarIsSticky);
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks presses of the window reach the bar only while it is in the window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnAttachedToVisualTreeAndOnDetachedFromVisualTree_WatchTheWindow() =>
        await Assert.That(static () => Gen.Bool.Sample(
            static detach =>
            {
                AppBar bar = new() { Height = 0 };
                global::Avalonia.Controls.StackPanel panel = new();
                panel.Children.Add(bar);
                using ControlHost host = new(panel);
                if (detach)
                {
                    _ = panel.Children.Remove(bar);
                }

                global::Avalonia.Point point = new(1, 1);
                host.Window.MouseDown(point, MouseButton.Right);
                host.Window.MouseUp(point, MouseButton.Right);
                return bar.IsOpen != detach;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
