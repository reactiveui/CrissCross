// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Interop;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.TaskBar;
using CsCheck;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.TaskBar;
using CsCheck;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>TaskBarService</c> and <c>TaskBarProgress</c>.</summary>
public sealed class TaskBarServicePropertyTests
{
    /// <summary>Verifies the last state applied to a window is the one reported.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetState_ReportsTheLastAppliedState()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var window = new Window();
            try
            {
                var handle = new WindowInteropHelper(window).EnsureHandle();
                Gen.Select(Gen.Enum<TaskBarProgressState>(), Gen.Bool, Gen.Int[0, 3], Drawn.Of).Array[1, 6].Sample(
                    steps =>
                    {
                        var service = new TaskBarService();
                        var expected = TaskBarProgressState.None;
                        var stored = false;
                        foreach (var (state, byHandle, way) in steps)
                        {
                            var applied = Apply(service, window, byHandle, way, state);
                            if (applied && way < 1 + 1)
                            {
                                expected = state;
                                stored = true;
                            }
                            else if (applied && !stored)
                            {
                                // A value with no state ever given shows as normal progress.
                                expected = TaskBarProgressState.Normal;
                                stored = true;
                            }

                            if (service.GetState(window) != expected || service.GetState(handle) != expected)
                            {
                                return false;
                            }
                        }

                        return true;
                    },
                    iter: 20,
                    threads: 1);
                return true;
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Verifies an unloaded window is updated when it loads.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnloadedWindow_IsUpdatedLater()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var window = new Window();
            try
            {
                const TaskBarProgressState State = TaskBarProgressState.Paused;
                var deferred = TaskBarProgress.SetState(window, State)
                    && !TaskBarProgress.SetValue(window, State, 1, 1)
                    && !TaskBarProgress.SetValue(window, State, -1)
                    && !TaskBarProgress.SetValue(window, State, int.MaxValue);
                window.Show();
                window.RaiseEvent(new(System.Windows.FrameworkElement.LoadedEvent));
                return deferred;
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Verifies a window that has a handle but has not loaded has its state remembered at once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetState_BeforeLoad_WithAHandle_IsRememberedAtOnce()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var window = new Window();
            try
            {
                var handle = new WindowInteropHelper(window).EnsureHandle();
                var service = new TaskBarService();
                Gen.Enum<TaskBarProgressState>().Sample(
                    state =>
                    {
                        if (!service.SetState(window, state) || service.GetState(handle) != state)
                        {
                            throw new InvalidOperationException($"{state} was not remembered.");
                        }
                    },
                    iter: 20,
                    threads: 1);
                return true;
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Verifies the call for an unloaded window is made once, when it loads, and remembered then.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetState_BeforeTheHandleExists_IsMadeOnceOnLoad()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var window = new Window();
            try
            {
                var service = new TaskBarService();
                var accepted = service.SetState(window, TaskBarProgressState.Paused)
                    && service.GetState(window) == TaskBarProgressState.None;
                var handle = new WindowInteropHelper(window).EnsureHandle();
                var waiting = service.GetState(handle) == TaskBarProgressState.None;
                window.RaiseEvent(new(System.Windows.FrameworkElement.LoadedEvent));
                var applied = service.GetState(handle) == TaskBarProgressState.Paused;

                // A later load of the same window must not bring the first state back.
                _ = service.SetState(handle, TaskBarProgressState.Error);
                window.RaiseEvent(new(System.Windows.FrameworkElement.LoadedEvent));
                return accepted && waiting && applied && service.GetState(handle) == TaskBarProgressState.Error;
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Makes one call on the service.</summary>
    /// <param name="service">The service.</param>
    /// <param name="window">The window.</param>
    /// <param name="byHandle">True to pass the handle.</param>
    /// <param name="way">Which call to make; the first two set a state.</param>
    /// <param name="state">The state.</param>
    /// <returns>Whether the call succeeded.</returns>
    private static bool Apply(TaskBarService service, Window window, bool byHandle, int way, TaskBarProgressState state)
    {
        var handle = new WindowInteropHelper(window).Handle;
        if (way == 0)
        {
            return byHandle ? service.SetState(handle, state) : service.SetState(window, state);
        }

        if (way == 1)
        {
            return byHandle ? service.SetValue(handle, state, 1, 1) : service.SetValue(window, state, 1, 1);
        }

        return byHandle ? service.SetValue(handle, 1, 1) : service.SetValue(window, 1, 1);
    }
}
