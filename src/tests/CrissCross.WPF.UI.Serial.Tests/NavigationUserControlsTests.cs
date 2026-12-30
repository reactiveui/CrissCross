// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Examples of hosting navigation in a user control.</summary>
public sealed class NavigationUserControlsTests
{
    /// <summary>A control without a frame gets one as its content, with its settings.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EnsureHost_MakesAFrame()
    {
        NavigationUserControl control = new() { Name = "host" };
        NavigationUserControls.EnsureHost(control, control);
        var frame = control.NavigationFrame;
        NavigationUserControls.EnsureHost(control, control);
        await Assert.That(frame is not null
            && ReferenceEquals(control.Content, frame)
            && ReferenceEquals(control.NavigationFrame, frame)
            && frame.HostName == "host").IsTrue();
    }
}
