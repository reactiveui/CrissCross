// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
#if REACTIVE_SHIM
using Flyout = CrissCross.Reactive.WinUI.UI.Controls.Flyout;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Flyout = CrissCross.WinUI.UI.Controls.Flyout;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>Flyout</c>.</summary>
public sealed partial class FlyoutPropertyTests
{
    /// <summary>The flyout is open exactly when the last request was to show it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowAndHide_TheLastRequestWins() =>
        await Assert.That(await UiProperty.Sample(
            static () => new Flyout(),
            Gen.Bool.Array[1, 8],
            static (flyout, requests) =>
            {
                foreach (var show in requests)
                {
                    if (show)
                    {
                        flyout.Show();
                    }
                    else
                    {
                        flyout.Hide();
                    }
                }

                return flyout.IsOpen == requests[^1];
            })).IsTrue();

    /// <summary>The popup opening announces it once, and the popup closing also leaves the flyout closed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnPopupOpenedAndOnPopupClosed_RaiseOneEventEach() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ProbeFlyout(),
            Gen.Bool.Array[1, 6],
            static (flyout, opens) =>
            {
                var args = new RoutedEventArgs();
                List<bool> raised = [];
                EventHandler<RoutedEventArgs> opened = (_, seen) => raised.Add(ReferenceEquals(seen, args));
                EventHandler<RoutedEventArgs> closed = (_, seen) => raised.Add(!ReferenceEquals(seen, args));
                flyout.Opened += opened;
                flyout.Closed += closed;
                var closedAfterwards = true;
                foreach (var open in opens)
                {
                    flyout.Show();
                    if (open)
                    {
                        flyout.Open(args);
                        closedAfterwards &= flyout.IsOpen;
                    }
                    else
                    {
                        flyout.Close(args);
                        closedAfterwards &= !flyout.IsOpen;
                    }
                }

                flyout.Opened -= opened;
                flyout.Closed -= closed;
                return closedAfterwards && raised.Count == opens.Length && raised.ToArray().AsSpan().SequenceEqual(opens);
            })).IsTrue();

    /// <summary>Exposes the protected popup notifications.</summary>
    private sealed class ProbeFlyout : Flyout
    {
        /// <summary>Reports that the popup opened.</summary>
        /// <param name="args">The event data.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Open(RoutedEventArgs args) => OnPopupOpened(args);

        /// <summary>Reports that the popup closed.</summary>
        /// <param name="args">The event data.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Close(RoutedEventArgs args) => OnPopupClosed(args);
    }
}
