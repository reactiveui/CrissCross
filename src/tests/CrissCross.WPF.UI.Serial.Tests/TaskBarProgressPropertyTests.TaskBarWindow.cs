// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Interop;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.TaskBar;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.TaskBar;
#endif
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>TaskBarProgress</c>.</summary>
public sealed class TaskBarProgressPropertyTests
{
    /// <summary>The progress given.</summary>
    private const int Current = 40;

    /// <summary>The total the progress counts towards.</summary>
    private const int Total = 100;

    /// <summary>A loaded window takes progress at once, the same way its handle does.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    /// <exception cref="TimeoutException">The window did not load.</exception>
    [Test]
    public async Task ALoadedWindow_TakesProgressAtOnce()
    {
        const double OffScreen = -20_000D;
        var window = new Window { Left = OffScreen, Top = OffScreen, ShowActivated = false, ShowInTaskbar = false };
        try
        {
            TaskCompletionSource<bool> loaded = new(TaskCreationOptions.RunContinuationsAsynchronously);
            window.Loaded += (_, _) => loaded.TrySetResult(true);
            window.Show();
            if (!await UiWait.Within(loaded.Task))
            {
                throw new TimeoutException("The window did not load.");
            }

            const TaskBarProgressState State = TaskBarProgressState.Paused;
            var handle = new WindowInteropHelper(window).Handle;
            var service = new TaskBarService();
            await Assert.That(TaskBarProgress.SetState(window, State) == TaskBarProgress.SetState(handle, State)
                        && TaskBarProgress.SetValue(window, State, Current, Total) == TaskBarProgress.SetValue(handle, State, Current, Total)
                        && service.SetState(window, State) == service.SetState(handle, State)
                        && service.SetValue(window, State, Current, Total) == service.SetValue(handle, State, Current, Total)
                        && service.SetValue(window, Current, Total) == service.SetValue(handle, Current, Total)
                        && service.GetState(window) == service.GetState(handle)).IsTrue();
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>A window that has not loaded takes the progress given to it when it does.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnUnloadedWindow_TakesProgressWhenItLoads()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            const TaskBarProgressState State = TaskBarProgressState.Error;
            var window = new Window();
            try
            {
                var handle = new WindowInteropHelper(window).EnsureHandle();
                var service = new TaskBarService();
                _ = TaskBarProgress.SetState(window, State);
                _ = TaskBarProgress.SetValue(window, State, Current, Total);
                _ = service.SetValue(window, State, Current, Total);
                _ = service.SetValue(window, Current, Total);
                window.RaiseEvent(new(FrameworkElement.LoadedEvent));
                return service.GetState(window) == service.GetState(handle);
            }
            finally
            {
                window.Close();
            }
        }
    }
}
