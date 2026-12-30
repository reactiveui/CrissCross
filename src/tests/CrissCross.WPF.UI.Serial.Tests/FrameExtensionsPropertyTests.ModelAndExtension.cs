// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Extensions;
using CrissCross.Reactive.WPF.UI.Hardware;
using CsCheck;
using Frame = System.Windows.Controls.Frame;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Extensions;
using CrissCross.WPF.UI.Hardware;
using CsCheck;
using Frame = System.Windows.Controls.Frame;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>FrameExtensions</c>.</summary>
public sealed class FrameExtensionsPropertyTests
{
    /// <summary>Verifies a frame reports its content's context and can forget its history.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FrameExtensions_ReadAndClean()
    {
        var context = new object();
        var frame = new Frame();
        var empty = frame.ContentDataContext is null;

        // A frame navigates asynchronously, so each page is waited for.
        var first = await NavigateTo(frame, new System.Windows.Controls.Border());
        var second = await NavigateTo(frame, new System.Windows.Controls.Border { DataContext = context });
        var hadHistory = frame.CanGoBack;

        // Frame's own DataContext property hides the older extension property, so it is read through its accessor.
        var shown = ReferenceEquals(frame.ContentDataContext, context)
            && ReferenceEquals(FrameExtensions.get_DataContext(frame), context);
        frame.CleanNavigation();
        await Assert.That(empty && first && second && shown && hadHistory && !frame.CanGoBack).IsTrue();
    }

    /// <summary>Navigates a frame and waits for the page to arrive.</summary>
    /// <param name="frame">The frame.</param>
    /// <param name="page">The page.</param>
    /// <returns>True when it arrived in time.</returns>
    private static async Task<bool> NavigateTo(Frame frame, object page)
    {
        TaskCompletionSource<bool> arrived = new(TaskCreationOptions.RunContinuationsAsynchronously);
        frame.Navigated += (_, _) => arrived.TrySetResult(true);
        _ = frame.Navigate(page);
        return await UiWait.Within(arrived.Task);
    }
}
