// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Automation.Provider;
using Microsoft.UI.Xaml.Controls.Primitives;
#if REACTIVE_SHIM
using Flyout = Microsoft.UI.Xaml.Controls.Flyout;
using SplitButton = CrissCross.Reactive.WinUI.UI.Controls.SplitButton;
using TextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Flyout = Microsoft.UI.Xaml.Controls.Flyout;
using SplitButton = CrissCross.WinUI.UI.Controls.SplitButton;
using TextBlock = Microsoft.UI.Xaml.Controls.TextBlock;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks a click on the toggle part of a <c>SplitButton</c>.</summary>
public sealed partial class SplitButtonPropertyTests
{
    /// <summary>A click on the part opens the flyout, and without one leaves the part released.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TogglePart_Clicked_OpensOnlyAFlyoutThatExists()
    {
        using var button = new SplitButton { Content = "split" };
        var seen = string.Empty;

        await TestWindow.Show(button, async () =>
        {
            var part = TestWindow.Find<ToggleButton>(button, nameof(ToggleButton))!;
            var toggle = (IToggleProvider)FrameworkElementAutomationPeer.CreatePeerForElement(part).GetPattern(PatternInterface.Toggle);
            var clicks = 0;
            part.Click += (_, _) => clicks++;
            toggle.Toggle();
            _ = await TestWindow.WaitUntil(() => clicks == 1);
            var without = $"{button.IsDropDownOpen} {part.IsChecked}";
            button.Flyout = new Flyout { Content = new TextBlock { Text = "menu" } };
            toggle.Toggle();
            var opened = await TestWindow.WaitUntil(() => button.IsDropDownOpen);
            seen = $"{without} {opened} {part.IsChecked}";
            button.IsDropDownOpen = false;
        });

        await Assert.That(seen).IsEqualTo("False False True True");
    }
}
