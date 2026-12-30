// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls.Primitives;

#if REACTIVE_SHIM
using DynamicScrollBar = CrissCross.Reactive.WinUI.UI.Controls.DynamicScrollBar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using DynamicScrollBar = CrissCross.WinUI.UI.Controls.DynamicScrollBar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what a scroll of the native scroll bar does.</summary>
public sealed partial class DynamicScrollBarTests
{
    /// <summary>The position scrolled to.</summary>
    private const double ScrolledTo = 4D;

    /// <summary>The largest value of the bar.</summary>
    private const double Largest = 10D;

    /// <summary>Without a subscriber the bar still takes the position.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Scrolled_WithoutASubscriber_TakesThePosition()
    {
        var bar = new DynamicScrollBar { Maximum = Largest };

        DynamicScrollBar.Scrolled(bar, ScrolledTo, new());

        await Assert.That(bar.Value).IsEqualTo(ScrolledTo);
    }

    /// <summary>A scroll of the native bar is announced with its own data.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnScrollBarScroll_AnnouncesTheNativeData()
    {
        var bar = new DynamicScrollBar { Maximum = Largest, Value = ScrolledTo };
        var data = new ScrollEventArgs();
        ScrollEventArgs? announced = null;
        bar.Scroll += (_, e) => announced = e;

        bar.OnScrollBarScroll(bar, data);

        await Assert.That(announced).IsSameReferenceAs(data);
        await Assert.That(bar.Value).IsEqualTo(data.NewValue);
    }
}
