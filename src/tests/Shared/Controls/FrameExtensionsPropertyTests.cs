// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Extensions;
using Microsoft.UI.Xaml.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Extensions;
using Microsoft.UI.Xaml.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows.Controls;
using CrissCross.Reactive.WPF.UI.Extensions;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows.Controls;
using CrissCross.WPF.UI.Extensions;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>FrameExtensions</c>.</summary>
public sealed class FrameExtensionsPropertyTests
{
    /// <summary>A frame that shows nothing has no data context.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContentDataContext_OfAnEmptyFrame_IsNothing() =>
        await Assert.That(new Frame().ContentDataContext is null).IsTrue();

    /// <summary>A missing frame has no data context.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContentDataContext_WithoutAFrame_IsNothing()
    {
        Frame frame = null!;

        await Assert.That(frame.ContentDataContext).IsNull();
    }
}
