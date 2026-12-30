// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF;
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF;
using CrissCross.WPF.UI;
#endif
#if REACTIVELIST_REACTIVE
using Grid = CrissCross.Reactive.WPF.UI.Controls.Grid;
#else
using Grid = CrissCross.WPF.UI.Controls.Grid;
#endif
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks what keys and mouse presses do to the app bars.</summary>
public sealed partial class AppBarInputPropertyTests
{
    /// <summary>The longest run of changes tried.</summary>
    private const int LongestRun = 10;

    /// <summary>Verifies Windows+Z shows a hidden bar and hides a shown one that is not pinned.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ForKey_TogglesWithWindowsZ()
    {
        Gen.Select(Gen.OneOf(Gen.Const(Key.Z), Gen.Const(Key.A)), Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(static (key, windows, shown, sticky) =>
        {
            bool? expected = Drawn.Of(key, windows, shown, sticky) switch
            {
                (Key.Z, true, false, _) => true,
                (Key.Z, true, true, false) => false,
                _ => null,
            };
            return AppBarInput.ForKey(key, windows, shown, sticky) == expected;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies a right press shows a hidden bar, and another press outside hides a shown one that is not pinned.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ForMouse_ShowsOnRightAndHidesOutside()
    {
        var buttons = Gen.OneOf(Gen.Const(MouseButton.Left), Gen.Const(MouseButton.Right), Gen.Const(MouseButton.Middle));
        var states = Gen.OneOf(Gen.Const(MouseButtonState.Pressed), Gen.Const(MouseButtonState.Released));
        Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, states, buttons, Drawn.Of).Sample(static (over, shown, sticky, state, button) =>
        {
            bool? expected = null;
            if (!over && !shown && state == MouseButtonState.Pressed && button == MouseButton.Right)
            {
                expected = true;
            }
            else if (!over && shown && !sticky && button != MouseButton.Right)
            {
                expected = false;
            }

            return AppBarInput.ForMouse(over, shown, sticky, state, button) == expected;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies a bar with storyboards follows each change, and one without them never moves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Turn_FollowsEachChange()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var changes = Gen.OneOf(Gen.Const((bool?)true), Gen.Const((bool?)false), Gen.Const((bool?)null)).Array[0, LongestRun];
            Gen.Select(Gen.Bool, changes, Drawn.Of).Sample(
                static (has, run) =>
                {
                    var storyboard = has ? new Storyboard() : null;
                    var shown = false;
                    var expected = false;
                    foreach (var change in run)
                    {
                        if (change is { } show)
                        {
                            shown = AppBarInput.Turn(storyboard, shown, show);
                            expected = has && show;
                        }

                        if (shown != expected)
                        {
                            return false;
                        }
                    }

                    return true;
                },
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies asking for a bar shows and pins an enabled one, and hides a disabled one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Show_DependsOnWhetherTheBarIsEnabled()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
                static (shown, pinned, enabled, sticky, has) =>
                {
                    var storyboard = has ? new Storyboard() : null;
                    var next = AppBarInput.Show(new(shown, pinned), enabled, sticky, storyboard, storyboard);
                    return next == new AppBarPosition(has ? enabled : shown, enabled ? sticky : pinned);
                },
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies the app bar control takes pointer and window events, and a released button moves nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AppBar_TakesPointerEvents()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var bar = new AppBar();
            var window = new Window { Content = bar };
            window.Show();
            try
            {
                bar.RaiseEvent(new(FrameworkElement.LoadedEvent));
                Pointer(bar.BottomAppBar, window);
                bar.RaiseEvent(new(FrameworkElement.UnloadedEvent));
                return bar.BottomAppBar.ActualHeight == 0;
            }
            finally
            {
                bar.StopAppBarListeners();
                window.Close();
            }
        }
    }

    /// <summary>Verifies a window with a bar in its template takes pointer events.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ModernWindow_TakesPointerEvents()
    {
        var root = new FrameworkElementFactory(typeof(Grid)) { Name = BarPart };
        root.AppendChild(new(typeof(ViewModelRoutedViewHost)) { Name = "NavigationFrame" });
        var window = new ModernWindow { Template = new(typeof(ModernWindow)) { VisualTree = root } };
        _ = window.ApplyTemplate();
        var bar = (Grid)window.Template.FindName(BarPart, window);
        bar.Resources["Show"] = new Storyboard();
        bar.Resources["Hide"] = new Storyboard();
        window.OnApplyTemplate();
        Pointer(bar, window);
        var unpinned = !window.AppBarIsSticky;
        window.Close();
        await Assert.That(unpinned).IsTrue();
    }

    /// <summary>Moves the pointer onto and off the bar, pressing the window both times.</summary>
    /// <param name="bar">The bar.</param>
    /// <param name="window">The window.</param>
    private static void Pointer(UIElement bar, Window window)
    {
        foreach (var moved in new[] { Mouse.MouseEnterEvent, Mouse.MouseLeaveEvent })
        {
            bar.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, 0) { RoutedEvent = moved });
            window.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = Mouse.PreviewMouseDownEvent });
        }
    }
}
