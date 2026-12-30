// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the scrolling that the passive and dynamic scroll viewers share.</summary>
public sealed partial class PassiveScrollingTests
{
    /// <summary>Attaching passes the settings of the host on to the viewer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Attach_AppliesTheSettings()
    {
        var host = new PassiveScrollViewer { IsScrollSpillEnabled = false, VerticalScrollMode = ScrollMode.Disabled };
        var viewer = new ScrollViewer();
        PassiveScrolling.Attach(host, viewer, new Microsoft.UI.Xaml.Controls.Border());
        var applied = !viewer.IsVerticalScrollChainingEnabled && viewer.VerticalScrollMode == ScrollMode.Disabled;
        PassiveScrolling.Attach(host, null, null);
        await Assert.That(applied).IsTrue();
    }

    /// <summary>Without a viewer there is nothing to apply.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_WithoutAViewer_DoesNothing()
    {
        var viewer = new PassiveScrollViewer();
        await Assert.That(() => PassiveScrolling.Apply(viewer)).ThrowsNothing();
    }

    /// <summary>A missing offset stays missing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClampOffset_Null_StaysNull() =>
        await Assert.That(PassiveScrolling.ClampOffset(null)).IsNull();
}
