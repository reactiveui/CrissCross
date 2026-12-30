// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Extensions;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Extensions;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the frame extensions without a frame.</summary>
public sealed partial class FrameExtensionsTests
{
    /// <summary>Without a frame there is no data context to read and no journal to clear.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CleanNavigation_WithoutAFrame_DoesNothing()
    {
        Frame frame = null!;

        frame.CleanNavigation();

        await Assert.That(frame.ContentDataContext).IsNull();
    }
}
