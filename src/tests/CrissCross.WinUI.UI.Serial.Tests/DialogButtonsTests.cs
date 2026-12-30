// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Automation.Provider;
using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using LibraryButton = CrissCross.Reactive.WinUI.UI.Controls.Button;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using LibraryButton = CrissCross.WinUI.UI.Controls.Button;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks which clicks <see cref="DialogButtons"/> reports.</summary>
public sealed class DialogButtonsTests
{
    /// <summary>Clicks are reported between attaching and detaching, and not afterwards.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Detach_StopsReportingClicks()
    {
        // The dialog template holds the buttons of this library.
        var secondary = new LibraryButton();
        var heard = new List<ContentDialogButton>();
        var buttons = new DialogButtons(name => name == DialogButtons.SecondaryPart ? secondary : null, heard.Add);
        var reported = false;

        // A button that no window shows does not raise its click.
        await TestWindow.Show(secondary, async () =>
        {
            buttons.Attach();
            Click(secondary);
            reported = await TestWindow.WaitUntil(() => heard.Count == 1);
            buttons.Detach();
            Click(secondary);
        });

        await Assert.That(reported).IsTrue();
        await Assert.That(heard).Count().IsEqualTo(1);
    }

    /// <summary>A template without buttons is accepted.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Detach_WithoutButtons_IsAccepted()
    {
        var reported = 0;
        var buttons = new DialogButtons(static _ => null, _ => reported++);

        buttons.Attach();
        buttons.Update(true, true);
        buttons.Detach();

        await Assert.That(reported).IsEqualTo(0);
    }

    /// <summary>Clicks a button as a user's assistive technology would.</summary>
    /// <param name="button">The button.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void Click(Microsoft.UI.Xaml.Controls.Button button) =>
        ((IInvokeProvider)FrameworkElementAutomationPeer.CreatePeerForElement(button).GetPattern(PatternInterface.Invoke)).Invoke();
}
