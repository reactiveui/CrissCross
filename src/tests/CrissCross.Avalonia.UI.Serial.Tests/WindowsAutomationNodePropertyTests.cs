// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.Versioning;
using Avalonia.Automation.Peers;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif
using AvaloniaWindow = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <c>WindowsAutomationNode</c>.</summary>
[SupportedOSPlatform("windows")]
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class WindowsAutomationNodePropertyTests
{
    /// <summary>The height of each button.</summary>
    private const double Row = 20;

    /// <summary>Checks a screen reader can walk from the window to its controls and back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Tree_CanBeWalkedFromParentToChildAndBack()
    {
        var first = new global::Avalonia.Controls.Button { Content = "first", Height = Row };
        var second = new global::Avalonia.Controls.Button { Content = "second", Height = Row };
        var window = new AvaloniaWindow { Content = new global::Avalonia.Controls.StackPanel { Children = { first, second } } };
        window.Show();
        window.UpdateLayout();

        // Focus moves before the registration starts, because announcing a later move calls Windows.
        _ = second.Focus();
        using var context = new WindowsAutomationContext(window);
        var root = context.RootNode;
        var firstNode = context.Node(ControlAutomationPeer.CreatePeerForElement(first));
        var secondNode = context.Node(ControlAutomationPeer.CreatePeerForElement(second));
        var parent = (WindowsAutomationNode)firstNode.Navigate(WindowsNavigateDirection.Parent)!;

        await Assert.That(parent.Navigate(WindowsNavigateDirection.FirstChild)).IsSameReferenceAs(firstNode);
        await Assert.That(parent.Navigate(WindowsNavigateDirection.LastChild)).IsSameReferenceAs(secondNode);
        await Assert.That(firstNode.Navigate(WindowsNavigateDirection.NextSibling)).IsSameReferenceAs(secondNode);
        await Assert.That(secondNode.Navigate(WindowsNavigateDirection.PreviousSibling)).IsSameReferenceAs(firstNode);
        await Assert.That(firstNode.Navigate(WindowsNavigateDirection.PreviousSibling)).IsNull();
        await Assert.That(root.Navigate(WindowsNavigateDirection.Parent)).IsNull();
        await Assert.That(root.Navigate(WindowsNavigateDirection.NextSibling)).IsNull();
        await Assert.That(root.GetFragmentRoot()).IsSameReferenceAs(root);
        await Assert.That(root.GetEmbeddedFragmentRoots()).IsEmpty();
        await Assert.That(root.GetProviderOptions()).IsGreaterThan(0);
        await Assert.That(firstNode.GetHostRawElementProvider()).IsNull();
        await Assert.That(firstNode.GetRuntimeId()[1]).IsNotEqualTo(secondNode.GetRuntimeId()[1]);
        await Assert.That(secondNode.GetBoundingRectangle().Top).IsGreaterThan(firstNode.GetBoundingRectangle().Top);

        await Assert.That(root.GetFocus()).IsSameReferenceAs(secondNode);
        window.Close();
    }
}
