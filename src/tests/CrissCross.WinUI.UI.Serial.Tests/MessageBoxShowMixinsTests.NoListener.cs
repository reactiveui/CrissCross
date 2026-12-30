// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks a request that no window listens for.</summary>
public sealed partial class MessageBoxShowMixinsTests
{
    /// <summary>A request with custom buttons for a window without a listener fails.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MessageBoxShow_WithCustomButtonsAndNoListener_Throws()
    {
        var requester = new TestMessageWindow($"nobody-{Guid.NewGuid():n}");

        await Assert.That(async () => await requester.MessageBoxShow(new CustomMessageBoxRequest { Buttons = (string[])["one"] }))
            .Throws<InvalidOperationException>();
    }
}
