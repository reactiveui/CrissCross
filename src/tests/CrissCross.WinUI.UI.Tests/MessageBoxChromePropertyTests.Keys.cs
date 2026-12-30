// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using ReactiveUI;
using Windows.System;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the keys of a <c>MessageBoxChrome</c>.</summary>
public sealed partial class MessageBoxChromePropertyTests
{
    /// <summary>Enter presses a primary button that is shown, and Escape presses the close button.</summary>
    /// <param name="key">The pressed key.</param>
    /// <param name="hasPrimary">Whether the primary button has a label.</param>
    /// <param name="handled">Whether the key was already used.</param>
    /// <param name="expected">The buttons that were pressed.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(VirtualKey.Enter, true, false, "True Primary")]
    [Arguments(VirtualKey.Enter, false, false, "False ")]
    [Arguments(VirtualKey.Escape, false, false, "True Close")]
    [Arguments(VirtualKey.Escape, false, true, "False ")]
    [Arguments(VirtualKey.A, true, false, "False ")]
    public async Task HandleKey_PressesTheButtonOfTheKey(VirtualKey key, bool hasPrimary, bool handled, string expected)
    {
        var pressed = new List<Controls.MessageBoxButton>();
        var chrome = new MessageBoxChrome { PrimaryButtonText = hasPrimary ? "Ok" : string.Empty, TemplateButtonCommand = ReactiveCommand.Create<Controls.MessageBoxButton>(pressed.Add) };

        var used = MessageBoxChrome.HandleKey(chrome, key, handled);

        await Assert.That($"{used} {string.Join(",", pressed)}").IsEqualTo(expected);
    }

    /// <summary>A key or a click without a command is used up and does no harm.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HandleKey_WithoutACommand_DoesNothing()
    {
        var chrome = new MessageBoxChrome();

        var used = MessageBoxChrome.HandleKey(chrome, VirtualKey.Escape, false);

        await Assert.That(used).IsTrue();
        await Assert.That(chrome.TemplateButtonCommand).IsNull();
    }

    /// <summary>A second template takes over the buttons, and a click is reported once.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_Again_ReportsAClickOnce()
    {
        const string CloseName = "PART_CloseButton";
        var pressed = 0;
        var chrome = new MessageBoxChrome { TemplateButtonCommand = ReactiveCommand.Create<Controls.MessageBoxButton>(_ => pressed++) };
        var replaced = false;
        var clicked = false;

        await TestWindow.Show(chrome, async () =>
        {
            var old = FindOwnButton(chrome, CloseName)!;
            var template = chrome.Template;
            chrome.Template = null;
            chrome.Template = template;
            _ = chrome.ApplyTemplate();
            chrome.UpdateLayout();
            replaced = await TestWindow.WaitUntil(() => FindOwnButton(chrome, CloseName) is { } now && !ReferenceEquals(now, old));
            Invoke(old);
            Invoke(FindOwnButton(chrome, CloseName)!);
            clicked = await TestWindow.WaitUntil(() => pressed > 0);
        });

        await Assert.That(replaced).IsTrue();
        await Assert.That(clicked).IsTrue();
        await Assert.That(pressed).IsEqualTo(1);

        static void Invoke(Microsoft.UI.Xaml.Controls.Button button) =>
            ((Microsoft.UI.Xaml.Automation.Provider.IInvokeProvider)Microsoft.UI.Xaml.Automation.Peers.FrameworkElementAutomationPeer
                .CreatePeerForElement(button)
                .GetPattern(Microsoft.UI.Xaml.Automation.Peers.PatternInterface.Invoke)).Invoke();
    }

    /// <summary>Finds a button of the message box itself. Its title bar has parts of the same names, which close the window.</summary>
    /// <param name="root">The element to search below.</param>
    /// <param name="name">The name in the template.</param>
    /// <returns>The button, or null when there is none.</returns>
    private static Microsoft.UI.Xaml.Controls.Button? FindOwnButton(Microsoft.UI.Xaml.DependencyObject root, string name)
    {
        for (var index = 0; index < Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChildrenCount(root); index++)
        {
            var child = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChild(root, index);
            if (child is Controls.TitleBar)
            {
                continue;
            }

            if (child is Microsoft.UI.Xaml.Controls.Button button && string.Equals(button.Name, name, StringComparison.Ordinal))
            {
                return button;
            }

            if (FindOwnButton(child, name) is { } nested)
            {
                return nested;
            }
        }

        return null;
    }
}
