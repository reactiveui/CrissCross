// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Input;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using Border = System.Windows.Controls.Border;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CsCheck;
using Border = System.Windows.Controls.Border;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>TitleBar</c>.</summary>
public sealed partial class TitleBarPropertyTests
{
    /// <summary>The message that asks which part of a window is under the pointer.</summary>
    private const int HitTestMessage = 0x84;

    /// <summary>Verifies each template button reports itself and IsMaximized follows the host window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TemplateButtonCommand_ActsOnTheHostWindow()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            var bar = new TitleBar();
            var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            bar.Loaded += (_, _) => loaded.TrySetResult();
            var window = new System.Windows.Window { Content = bar };
            try
            {
                window.Show();
                if (!await UiWait.Within(loaded.Task))
                {
                    return false;
                }

                var raised = new List<TitleBarButtonType>();
                bar.MaximizeClicked += (_, _) => raised.Add(TitleBarButtonType.Maximize);
                bar.MinimizeClicked += (_, _) => raised.Add(TitleBarButtonType.Minimize);
                bar.HelpClicked += (_, _) => raised.Add(TitleBarButtonType.Help);
                bar.CloseClicked += (_, _) => raised.Add(TitleBarButtonType.Close);
                var press = (ICommand)bar.TemplateButtonCommand;

                press.Execute(TitleBarButtonType.Unknown);
                press.Execute(TitleBarButtonType.Help);
                press.Execute(TitleBarButtonType.Maximize);
                var maximized = bar.IsMaximized && window.WindowState == System.Windows.WindowState.Maximized;
                press.Execute(TitleBarButtonType.Restore);
                var restored = !bar.IsMaximized && window.WindowState == System.Windows.WindowState.Normal;
                press.Execute(TitleBarButtonType.Minimize);
                var minimized = !bar.IsMaximized && window.WindowState == System.Windows.WindowState.Minimized;
                press.Execute(TitleBarButtonType.Close);
                return maximized && restored && minimized && raised.SequenceEqual(
                [
                    TitleBarButtonType.Help,
                    TitleBarButtonType.Maximize,
                    TitleBarButtonType.Maximize,
                    TitleBarButtonType.Minimize,
                    TitleBarButtonType.Close,
                ]);
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Verifies a bar taken out of its window stops following it, and follows it again when put back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Unloading_StopsFollowingTheWindow()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            var bar = new TitleBar();
            var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var unloaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            bar.Loaded += (_, _) => loaded.TrySetResult();
            bar.Unloaded += (_, _) => unloaded.TrySetResult();
            var window = new System.Windows.Window { Content = bar };
            try
            {
                window.Show();
                if (!await UiWait.Within(loaded.Task))
                {
                    return false;
                }

                window.Content = null;
                if (!await UiWait.Within(unloaded.Task))
                {
                    return false;
                }

                window.WindowState = System.Windows.WindowState.Maximized;
                var ignored = !bar.IsMaximized;
                window.WindowState = System.Windows.WindowState.Normal;
                loaded = new(TaskCreationOptions.RunContinuationsAsynchronously);
                window.Content = bar;
                if (!await UiWait.Within(loaded.Task))
                {
                    return false;
                }

                window.WindowState = System.Windows.WindowState.Maximized;
                return ignored && bar.IsMaximized;
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Verifies raising the routed event calls the CloseClicked handlers until they are removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CloseClicked_ReachesItsHandlers() =>
        await Assert.That(await UiProperty.Sample(
            static () => new TitleBar(),
            UiValues.Count,
            static (owner, times) =>
            {
                var calls = 0;
                EventHandler<RoutedEventArgs> handler = (_, _) => calls++;
                owner.CloseClicked += handler;
                for (var i = 0; i < times; i++)
                {
                    owner.RaiseEvent(new(TitleBar.CloseClickedEvent));
                }

                owner.CloseClicked -= handler;
                owner.RaiseEvent(new(TitleBar.CloseClickedEvent));
                return calls == times;
            })).IsTrue();

    /// <summary>Verifies raising the routed event calls the MaximizeClicked handlers until they are removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximizeClicked_ReachesItsHandlers() =>
        await Assert.That(await UiProperty.Sample(
            static () => new TitleBar(),
            UiValues.Count,
            static (owner, times) =>
            {
                var calls = 0;
                EventHandler<RoutedEventArgs> handler = (_, _) => calls++;
                owner.MaximizeClicked += handler;
                for (var i = 0; i < times; i++)
                {
                    owner.RaiseEvent(new(TitleBar.MaximizeClickedEvent));
                }

                owner.MaximizeClicked -= handler;
                owner.RaiseEvent(new(TitleBar.MaximizeClickedEvent));
                return calls == times;
            })).IsTrue();

    /// <summary>Verifies raising the routed event calls the MinimizeClicked handlers until they are removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MinimizeClicked_ReachesItsHandlers() =>
        await Assert.That(await UiProperty.Sample(
            static () => new TitleBar(),
            UiValues.Count,
            static (owner, times) =>
            {
                var calls = 0;
                EventHandler<RoutedEventArgs> handler = (_, _) => calls++;
                owner.MinimizeClicked += handler;
                for (var i = 0; i < times; i++)
                {
                    owner.RaiseEvent(new(TitleBar.MinimizeClickedEvent));
                }

                owner.MinimizeClicked -= handler;
                owner.RaiseEvent(new(TitleBar.MinimizeClickedEvent));
                return calls == times;
            })).IsTrue();

    /// <summary>Verifies raising the routed event calls the HelpClicked handlers until they are removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HelpClicked_ReachesItsHandlers() =>
        await Assert.That(await UiProperty.Sample(
            static () => new TitleBar(),
            UiValues.Count,
            static (owner, times) =>
            {
                var calls = 0;
                EventHandler<RoutedEventArgs> handler = (_, _) => calls++;
                owner.HelpClicked += handler;
                for (var i = 0; i < times; i++)
                {
                    owner.RaiseEvent(new(TitleBar.HelpClickedEvent));
                }

                owner.HelpClicked -= handler;
                owner.RaiseEvent(new(TitleBar.HelpClickedEvent));
                return calls == times;
            })).IsTrue();

    /// <summary>A title bar given its own maximize action runs it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximizeActionOverride_IsRun()
    {
        var runs = 0;
        var titleBar = new TitleBar { MaximizeActionOverride = (_, _) => runs++ };
        titleBar.BeginInit();
        titleBar.EndInit();
        ((ICommand)titleBar.TemplateButtonCommand).Execute(TitleBarButtonType.Maximize);
        await Assert.That(runs).IsEqualTo(1);
    }

    /// <summary>The close button shuts down only when forced to.</summary>
    /// <param name="force">Whether to force.</param>
    /// <param name="expected">The call made.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true, "shutdown")]
    [Arguments(false, "close")]
    public async Task CloseOrShutDown_ShutsDownOnlyWhenForced(bool force, string expected)
    {
        var called = string.Empty;
        TitleBar.CloseOrShutDown(force, () => called = "shutdown", () => called = "close");

        await Assert.That(called).IsEqualTo(expected);
    }

    /// <summary>A title bar with no window, or with parts that are not elements, is left alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Attach_AndHitTests_IgnorePartsThatAreNotThere()
    {
        TitleBar.Attach(new(), null);
        var handled = false;
        TitleBarFrameParts parts = new(new Border(), null, true, "header", "title");
        _ = TitleBar.HandleWindowMessage([null], parts, HitTestMessage, 1, ref handled);
        await Assert.That(!TitleBar.IsOverContent("text", 1)).IsTrue();
    }
}
