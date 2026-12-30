// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Input;
using CsCheck;
using NativeWindow = System.Windows.Window;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks an app bar that leaves its window and comes back.</summary>
public sealed partial class AppBarPropertyTests
{
    /// <summary>The height of a shown bar.</summary>
    private const double ShownHeight = 88D;

    /// <summary>Verifies asking for the bar unsticks an enabled bar and leaves a disabled one as it was.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowAskedForAppBar_WritesStickyOnlyWhenEnabled()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Sample(
                static (enabled, sticky) =>
                {
                    AppBar bar = new() { AppBarEnabled = enabled };
                    bar.SetCurrentValue(AppBar.AppBarIsStickyProperty, sticky);
                    bar.ShowAskedForAppBar();
                    return bar.AppBarIsSticky == (!enabled && sticky);
                },
                threads: 1,
                iter: 20);
            return true;
        }
    }

    /// <summary>A bar that was removed and added again still closes on a click elsewhere in the window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReloadedBar_ClosesOnAClickInTheWindow()
    {
        var seen = "the bar did not load";
        _ = await HoldsAsync();

        await Assert.That(seen).IsEqualTo("shown True, hidden True");

        async Task<bool> HoldsAsync()
        {
            var bar = new AppBar();
            var panel = new System.Windows.Controls.Grid();
            _ = panel.Children.Add(bar);
            var window = new NativeWindow { Content = panel };
            try
            {
                window.Show();
                if (!await UiWait.Until(bar, () => bar.IsLoaded, FrameworkElement.ActualWidthProperty))
                {
                    return false;
                }

                var unloaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                bar.Unloaded += (_, _) => unloaded.TrySetResult();
                panel.Children.Remove(bar);
                if (!await UiWait.Within(unloaded.Task))
                {
                    return false;
                }

                var reloaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                bar.Loaded += (_, _) => reloaded.TrySetResult();
                _ = panel.Children.Add(bar);
                if (!await UiWait.Within(reloaded.Task))
                {
                    return false;
                }

                bar.ShowAppBar();
                var shown = await UiWait.Until(bar.BottomAppBar, () => Math.Abs(bar.BottomAppBar.Height - ShownHeight) <= double.Epsilon, FrameworkElement.HeightProperty);
                window.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = UIElement.PreviewMouseDownEvent });
                var hidden = await UiWait.Until(bar.BottomAppBar, () => bar.BottomAppBar.Height <= 0D, FrameworkElement.HeightProperty);
                seen = $"shown {shown}, hidden {hidden}";
                return true;
            }
            finally
            {
                window.Close();
            }
        }
    }
}
