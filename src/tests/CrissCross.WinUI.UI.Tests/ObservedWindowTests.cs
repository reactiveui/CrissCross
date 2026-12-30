// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>ObservedWindow</c>.</summary>
public sealed class ObservedWindowTests
{
    /// <summary>A change of the colors is passed on only until the observation is disposed.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Watch_FollowsOnlyTheWatchedWindow()
    {
        var window = OpenedWindows.Track(new Microsoft.UI.Xaml.Window());
        var updates = 0;
        var observed = new ObservedWindow(window, WindowBackdropType.None, false, _ => updates++);
        ObservedWindow.Notify(false, _ => updates++, observed);
        observed.Dispose();
        observed.Dispose();
        ObservedWindow.Notify(true, _ => updates++, observed);
        window.Close();

        await Assert.That(updates).IsEqualTo(1);
    }
}
