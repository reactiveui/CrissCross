// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using FluentNavigationWindow = CrissCross.Reactive.WinUI.UI.Controls.FluentNavigationWindow;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using FluentNavigationWindow = CrissCross.WinUI.UI.Controls.FluentNavigationWindow;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>FluentNavigationWindow</c>.</summary>
public sealed partial class FluentNavigationWindowPropertyTests
{
    /// <summary>The window hands out the parts of its frame, and can be disposed any number of times.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigationFrameAndCanNavigateBackAndNavigationTransitionsAndDispose_AreThoseOfTheFrame() =>
        await Assert.That(await UiProperty.SampleWindows(
            Gen.Int[1, 3],
            static times =>
            {
                var window = OpenedWindows.Track(new FluentNavigationWindow());
                var frame = window.NavigationFrame;
                var parts = ReferenceEquals(frame, window.NavigationFrame) && ReferenceEquals(window.CanNavigateBack, frame.CanNavigateBackObservable)
                    && ReferenceEquals(window.NavigationTransitions, frame.NavigationTransitions);
                for (var index = 0; index < times; index++)
                {
                    window.Dispose();
                }

                return parts;
            })).IsTrue();
}
