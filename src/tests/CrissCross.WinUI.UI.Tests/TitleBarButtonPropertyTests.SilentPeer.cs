// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Automation.Peers;

#if REACTIVE_SHIM
using TitleBarButton = CrissCross.Reactive.WinUI.UI.Controls.TitleBarButton;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using TitleBarButton = CrissCross.WinUI.UI.Controls.TitleBarButton;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks a button that offers no way to be invoked.</summary>
public sealed partial class TitleBarButtonPropertyTests
{
    /// <summary>Clicking a derived button that cannot be invoked does nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InvokeClick_WithoutAnInvokePattern_DoesNothing()
    {
        var button = new SilentButton();
        var clicks = 0;
        button.Click += (_, _) => clicks++;

        button.InvokeClick();
        await Task.Yield();

        await Assert.That(clicks).IsEqualTo(0);
    }

    /// <summary>A title bar button whose automation peer only describes it.</summary>
    private sealed partial class SilentButton : TitleBarButton
    {
        /// <inheritdoc />
        protected override AutomationPeer OnCreateAutomationPeer() => new FrameworkElementAutomationPeer(this);
    }
}
