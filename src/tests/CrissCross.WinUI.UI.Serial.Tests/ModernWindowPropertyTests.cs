// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive;
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the busy work and the navigation members of <c>ModernWindow</c>.</summary>
public sealed class ModernWindowPropertyTests
{
    /// <summary>The number of windows each property makes.</summary>
    private const int Runs = 8;

    /// <summary>The busy calls, the busy text and the busy visibility follow the requests sent to the window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BusyCallsAndBusyStatusTextAndBusyVisibility_FollowTheRequests() =>
        await Assert.That(static () => Gen.Select(Gen.OneOf("load", "save", "send"), Gen.Bool, UiValues.Text, static (call, busy, message) => new CallBusyAndMessage(call, busy, message))
                .Array[1, 8]
                .Sample(
                    static requests =>
                    {
                        var name = $"modern-{Guid.NewGuid():n}";
                        var window = new BusyProbe { Name = name };
                        try
                        {
                            string? text = null;
                            Visibility? visibility = null;
                            using var status = window.Status.Subscribe(value => text = value);
                            using var shown = window.Shown.Subscribe(value => visibility = value);
                            var requester = new TestMessageWindow(name);
                            OrderedDictionary<string, string> model = new(StringComparer.Ordinal);
                            foreach (var request in requests)
                            {
                                requester.IsBusy(request.Call, request.Busy, request.Message);
                                if (request.Busy)
                                {
                                    model[request.Call] = request.Message;
                                }
                                else
                                {
                                    _ = model.Remove(request.Call);
                                }

                                var latest = model.Count == 0 ? string.Empty : model.GetAt(model.Count - 1).Value;
                                var expected = model.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
                                if (text != latest || visibility != expected || !window.BusyCalls.SequenceEqual(model))
                                {
                                    return false;
                                }
                            }

                            return true;
                        }
                        finally
                        {
                            window.StopListening();
                            window.StopAppBarListeners();
                            window.Close();
                            window.Dispose();
                        }
                    },
                    iter: Runs,
                    threads: 1)).ThrowsNothing();

    /// <summary>The host name and the back setting are those of the navigation frame of the window, which stays.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HostNameAndNavigationFrameAndNavigateBackIsEnabledAndCanNavigateBackAndNavigationTransitions_AreThoseOfTheFrame() =>
        await Assert.That(static () => Gen.Select(UiValues.Text, Gen.Bool.Nullable(), Drawn.Of).Sample(
                static (suffix, canGoBack) =>
                {
                    var window = new BusyProbe();
                    try
                    {
                        var frame = window.NavigationFrame;
                        var host = $"host-{suffix}-{Guid.NewGuid():n}";
                        window.HostName = host;
                        window.NavigateBackIsEnabled = canGoBack;
                        return ReferenceEquals(window.NavigationFrame, frame)
                            && frame.HostName == host
                            && window.HostName == host
                            && frame.NavigateBackIsEnabled == canGoBack
                            && window.NavigateBackIsEnabled == canGoBack
                            && ReferenceEquals(window.CanNavigateBack, frame.CanNavigateBackObservable)
                            && ReferenceEquals(window.NavigationTransitions, frame.NavigationTransitions);
                    }
                    finally
                    {
                        window.StopListening();
                        window.StopAppBarListeners();
                        window.Close();
                        window.Dispose();
                    }
                },
                iter: Runs,
                threads: 1)).ThrowsNothing();

    /// <summary>Reaches the busy streams of the window.</summary>
    private sealed class BusyProbe : ModernWindow
    {
        /// <summary>Gets the busy text.</summary>
        internal IObservable<string> Status => BusyStatusText;

        /// <summary>Gets the visibility of the busy display.</summary>
        internal IObservable<Visibility> Shown => BusyVisibility;
    }
}
