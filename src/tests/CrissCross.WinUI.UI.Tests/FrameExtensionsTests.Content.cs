// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Extensions;
using Grid = Microsoft.UI.Xaml.Controls.Grid;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Extensions;
using Grid = Microsoft.UI.Xaml.Controls.Grid;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the data context of each kind of frame content.</summary>
public sealed partial class FrameExtensionsTests
{
    /// <summary>Only an element has a data context to read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContentDataContext_IsThatOfAnElement()
    {
        var data = new object();
        var frame = new Frame { Content = new Grid { DataContext = data } };

        var ofElement = frame.ContentDataContext;
        frame.Content = "text";

        await Assert.That(ofElement).IsSameReferenceAs(data);
        await Assert.That(frame.ContentDataContext).IsNull();
    }
}
