// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Configuration;
#else
using CrissCross.WPF.UI.Configuration;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of tracking where a window is.</summary>
public sealed class WindowTrackingMixinsPropertyTests
{
    /// <summary>The largest length or position.</summary>
    private const int Largest = 1000;

    /// <summary>A saved placement comes back after the window has moved.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TrackWindowPlacement_RoundTripsThePlacement()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var length = Gen.Int[1, Largest];
            Gen.Select(length, length, length, length, Drawn.Of).Sample(
                static (width, height, left, top) =>
                {
                    Tracker tracker = new(new MemoryStore());
                    _ = tracker.Configure(new TrackingRequest<Window>()).TrackWindowPlacement();
                    Window window = new() { Width = width, Height = height, Left = left, Top = top };
                    tracker.Persist(window);
                    window.Width = 0;
                    window.Height = 0;
                    window.Left = 0;
                    window.Top = 0;
                    tracker.Apply(window);
                    return DoubleComparison.AreClose(window.Width, width)
                        && DoubleComparison.AreClose(window.Height, height)
                        && DoubleComparison.AreClose(window.Left, left)
                        && DoubleComparison.AreClose(window.Top, top);
                },
                threads: 1,
                iter: 30);
            return true;
        }
    }
}
