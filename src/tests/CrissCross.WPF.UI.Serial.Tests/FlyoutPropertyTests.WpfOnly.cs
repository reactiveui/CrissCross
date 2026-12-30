// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls.Primitives;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CsCheck;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>Flyout</c>.</summary>
public sealed class FlyoutPropertyTests
{
    /// <summary>Verifies raising the routed event calls the Opened handlers until they are removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Opened_ReachesItsHandlers() =>
        await Assert.That(await UiProperty.Sample(
            static () => new Flyout(),
            UiValues.Count,
            static (owner, times) =>
            {
                var calls = 0;
                EventHandler<RoutedEventArgs> handler = (_, _) => calls++;
                owner.Opened += handler;
                for (var i = 0; i < times; i++)
                {
                    owner.RaiseEvent(new(Flyout.OpenedEvent));
                }

                owner.Opened -= handler;
                owner.RaiseEvent(new(Flyout.OpenedEvent));
                return calls == times;
            })).IsTrue();

    /// <summary>Verifies raising the routed event calls the Closed handlers until they are removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Closed_ReachesItsHandlers() =>
        await Assert.That(await UiProperty.Sample(
            static () => new Flyout(),
            UiValues.Count,
            static (owner, times) =>
            {
                var calls = 0;
                EventHandler<RoutedEventArgs> handler = (_, _) => calls++;
                owner.Closed += handler;
                for (var i = 0; i < times; i++)
                {
                    owner.RaiseEvent(new(Flyout.ClosedEvent));
                }

                owner.Closed -= handler;
                owner.RaiseEvent(new(Flyout.ClosedEvent));
                return calls == times;
            })).IsTrue();

    /// <summary>A flyout raises its events as its popup opens and closes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Popup_OpeningAndClosing_IsReported()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            const double Side = 50D;
            var popup = new FrameworkElementFactory(typeof(Popup), "PART_Popup");
            popup.SetBinding(Popup.IsOpenProperty, new System.Windows.Data.Binding(nameof(Flyout.IsOpen)) { RelativeSource = System.Windows.Data.RelativeSource.TemplatedParent });
            var flyout = new Flyout { Template = new(typeof(Flyout)) { VisualTree = popup }, Width = Side, Height = Side };
            TaskCompletionSource opened = new(TaskCreationOptions.RunContinuationsAsynchronously);
            TaskCompletionSource closed = new(TaskCreationOptions.RunContinuationsAsynchronously);
            flyout.Opened += (_, _) => opened.TrySetResult();
            flyout.Closed += (_, _) => closed.TrySetResult();
            var window = new Window { Content = flyout };
            window.Show();
            try
            {
                _ = flyout.ApplyTemplate();
                flyout.IsOpen = true;
                var shown = await UiWait.Within(opened.Task);
                flyout.IsOpen = false;
                return shown && await UiWait.Within(closed.Task);
            }
            finally
            {
                window.Close();
            }
        }
    }
}
