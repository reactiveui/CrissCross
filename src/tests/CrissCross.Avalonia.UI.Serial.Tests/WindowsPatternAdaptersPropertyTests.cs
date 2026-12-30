// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif
using static CrissCross.Avalonia.UI.Tests.WindowsPatternForwardingFixtures;
using AvaloniaWindow = Avalonia.Controls.Window;
using WindowState = Avalonia.Controls.WindowState;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>WindowsPatternAdapters</c>.</summary>
public sealed class WindowsPatternAdaptersPropertyTests
{
    /// <summary>Checks the native side of each value and scroll pattern forwards to the peer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task NativeValueAndScrollPatterns_ForwardToThePeer()
    {
        using var context = new WindowsAutomationContext(new AvaloniaWindow());
        var peer = new EveryPatternPeer(new());
        var node = context.Node(peer);
        var value = (INativeValueProvider)WindowsPatternAdapters.GetProvider(node, WindowsPatternForwardingFixtures.ValuePatternId)!;
        var range = (INativeRangeValueProvider)WindowsPatternAdapters.GetProvider(node, WindowsPatternForwardingFixtures.RangeValuePatternId)!;
        var scroll = (INativeScrollProvider)WindowsPatternAdapters.GetProvider(node, ScrollPatternId)!;
        var item = (INativeScrollItemProvider)WindowsPatternAdapters.GetProvider(node, WindowsPatternForwardingFixtures.ScrollItemPatternId)!;

        value.SetValue("native");
        range.SetValue(NativeNumber);
        scroll.Scroll((int)ScrollAmount.SmallIncrement, (int)ScrollAmount.NoAmount);
        scroll.SetScrollPercent(NativePercent, NativePercent);
        item.ScrollIntoView();

        await Assert.That(value.ReadValue()).IsEqualTo("native");
        await Assert.That(value.ReadIsReadOnly()).IsTrue();
        await Assert.That(range.ReadValue()).IsEqualTo(NativeNumber);
        await Assert.That(range.ReadIsReadOnly()).IsTrue();
        await Assert.That(range.GetMinimum()).IsEqualTo(EveryPatternPeer.Low);
        await Assert.That(range.GetMaximum()).IsEqualTo(EveryPatternPeer.High);
        await Assert.That(range.GetSmallChange()).IsEqualTo(EveryPatternPeer.Small);
        await Assert.That(range.GetLargeChange()).IsEqualTo(EveryPatternPeer.Large);
        await Assert.That(peer.Scrolled).IsEqualTo(Drawn.Of(ScrollAmount.SmallIncrement, ScrollAmount.NoAmount));
        await Assert.That(scroll.GetHorizontalScrollPercent()).IsEqualTo(NativePercent);
        await Assert.That(scroll.GetVerticalScrollPercent()).IsEqualTo(NativePercent);
        await Assert.That(scroll.GetHorizontalViewSize()).IsEqualTo(EveryPatternPeer.Low);
        await Assert.That(scroll.GetVerticalViewSize()).IsEqualTo(EveryPatternPeer.High);
        await Assert.That(scroll.ReadHorizontallyScrollable()).IsTrue();
        await Assert.That(scroll.ReadVerticallyScrollable()).IsFalse();
    }

    /// <summary>Checks the native side of each action and selection pattern forwards to the peer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task NativeActionPatterns_ForwardToThePeer()
    {
        using var context = new WindowsAutomationContext(new AvaloniaWindow());
        var peer = new EveryPatternPeer(new());
        var node = context.Node(peer);
        ((INativeInvokeProvider)WindowsPatternAdapters.GetProvider(node, WindowsPatternForwardingFixtures.InvokePatternId)!).Invoke();
        var expand = (INativeExpandCollapseProvider)WindowsPatternAdapters.GetProvider(node, ExpandCollapsePatternId)!;
        expand.Expand();
        var expanded = expand.GetExpandCollapseState();
        expand.Collapse();
        var toggle = (INativeToggleProvider)WindowsPatternAdapters.GetProvider(node, WindowsPatternForwardingFixtures.TogglePatternId)!;
        toggle.Toggle();
        var item = (INativeSelectionItemProvider)WindowsPatternAdapters.GetProvider(node, WindowsPatternForwardingFixtures.SelectionItemPatternId)!;
        item.Select();
        item.AddToSelection();
        item.RemoveFromSelection();
        var selection = (INativeSelectionProvider)WindowsPatternAdapters.GetProvider(node, SelectionPatternId)!;

        await Assert.That(expanded).IsEqualTo((int)ExpandCollapseState.Expanded);
        await Assert.That(expand.GetExpandCollapseState()).IsEqualTo((int)ExpandCollapseState.Collapsed);
        await Assert.That(toggle.GetToggleState()).IsEqualTo((int)ToggleState.On);
        await Assert.That(string.Join(',', peer.Calls)).IsEqualTo("Invoke,Expand,Collapse,Toggle,Select,AddToSelection,RemoveFromSelection");
        await Assert.That(item.ReadIsSelected()).IsTrue();
        await Assert.That(item.GetSelectionContainer() is null).IsTrue();
        await Assert.That(selection.ReadCanSelectMultiple()).IsTrue();
        await Assert.That(selection.ReadIsSelectionRequired()).IsTrue();
        var selected = selection.GetSelection();
        await Assert.That(selected.Length).IsEqualTo(1);
        await Assert.That(selected[0]).IsSameReferenceAs((object)node);
    }

    /// <summary>Checks the native side of the window pattern forwards to the window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task NativeWindowPattern_ForwardsToTheWindow()
    {
        var window = new AvaloniaWindow();
        window.Show();
        using var context = new WindowsAutomationContext(window);
        var provider = (INativeWindowProvider)WindowsPatternAdapters.GetProvider(context.RootNode, WindowsPatternForwardingFixtures.WindowPatternId)!;
        var closed = false;
        window.Closed += (_, _) => closed = true;

        // UI Automation numbers maximized as one, unlike Avalonia.
        provider.SetVisualState(1);
        await Assert.That(window.WindowState).IsEqualTo(WindowState.Maximized);
        await Assert.That(provider.GetWindowVisualState()).IsEqualTo(1);
        await Assert.That(provider.ReadCanMaximize()).IsEqualTo(window.CanMaximize);
        await Assert.That(provider.ReadCanMinimize()).IsEqualTo(window.CanMinimize);
        await Assert.That(provider.ReadIsModal()).IsEqualTo(window.IsDialog);
        await Assert.That(provider.ReadIsTopmost()).IsEqualTo(window.Topmost);
        await Assert.That(provider.GetWindowInteractionState()).IsGreaterThan(0);
        await Assert.That(() => provider.WaitForInputIdle(-1)).Throws<ArgumentOutOfRangeException>();
        provider.Close();
        await Assert.That(closed).IsTrue();
    }

    /// <summary>Checks the value and range patterns read and write through the peer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task ValuePatterns_ForwardToThePeer()
    {
        using var context = new WindowsAutomationContext(new AvaloniaWindow());
        var peer = new EveryPatternPeer(new());
        var node = context.Node(peer);
        var value = (IWindowsValueProvider)WindowsPatternAdapters.GetProvider(node, WindowsPatternForwardingFixtures.ValuePatternId)!;
        var range = (IWindowsRangeValueProvider)WindowsPatternAdapters.GetProvider(node, WindowsPatternForwardingFixtures.RangeValuePatternId)!;

        await Assert.That(value.ReadValue()).IsEmpty();
        Gen.String.Sample(
            text =>
            {
                value.SetValue(text);
                return value.ReadValue() == text && peer.ValueText == text;
            },
            threads: 1);
        Gen.Double.Sample(
            number =>
            {
                range.SetValue(number);
                return BitConverter.DoubleToInt64Bits(range.ReadValue()) == BitConverter.DoubleToInt64Bits(number);
            },
            threads: 1);
        await Assert.That(value.ReadIsReadOnly()).IsTrue();
        await Assert.That(range.ReadIsReadOnly()).IsTrue();
        await Assert.That(range.GetMinimum()).IsEqualTo(EveryPatternPeer.Low);
        await Assert.That(range.GetMaximum()).IsEqualTo(EveryPatternPeer.High);
        await Assert.That(range.GetSmallChange()).IsEqualTo(EveryPatternPeer.Small);
        await Assert.That(range.GetLargeChange()).IsEqualTo(EveryPatternPeer.Large);
    }

    /// <summary>Checks the scroll patterns pass the amounts on and read the position back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task ScrollPatterns_ForwardToThePeer()
    {
        using var context = new WindowsAutomationContext(new AvaloniaWindow());
        var peer = new EveryPatternPeer(new());
        var node = context.Node(peer);
        var scroll = (IWindowsScrollProvider)WindowsPatternAdapters.GetProvider(node, ScrollPatternId)!;
        var item = (IWindowsScrollItemProvider)WindowsPatternAdapters.GetProvider(node, WindowsPatternForwardingFixtures.ScrollItemPatternId)!;
        var amounts = Gen.Int[0, (int)ScrollAmount.SmallIncrement];

        Gen.Select(amounts, amounts, Gen.Double, Gen.Double, Drawn.Of).Sample(
            (horizontal, vertical, across, down) =>
            {
                scroll.Scroll(horizontal, vertical);
                scroll.SetScrollPercent(across, down);
                return peer.Scrolled == Drawn.Of((ScrollAmount)horizontal, (ScrollAmount)vertical)
                    && BitConverter.DoubleToInt64Bits(scroll.GetHorizontalScrollPercent()) == BitConverter.DoubleToInt64Bits(across)
                    && BitConverter.DoubleToInt64Bits(scroll.GetVerticalScrollPercent()) == BitConverter.DoubleToInt64Bits(down);
            },
            threads: 1);
        item.ScrollIntoView();

        await Assert.That(scroll.GetHorizontalViewSize()).IsEqualTo(EveryPatternPeer.Low);
        await Assert.That(scroll.GetVerticalViewSize()).IsEqualTo(EveryPatternPeer.High);
        await Assert.That(scroll.ReadHorizontallyScrollable()).IsTrue();
        await Assert.That(scroll.ReadVerticallyScrollable()).IsFalse();
    }

    /// <summary>Checks the action patterns call the peer once each.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task ActionPatterns_ForwardToThePeer()
    {
        using var context = new WindowsAutomationContext(new AvaloniaWindow());
        var peer = new EveryPatternPeer(new());
        var node = context.Node(peer);
        ((IWindowsInvokeProvider)WindowsPatternAdapters.GetProvider(node, WindowsPatternForwardingFixtures.InvokePatternId)!).Invoke();
        var expand = (IWindowsExpandCollapseProvider)WindowsPatternAdapters.GetProvider(node, ExpandCollapsePatternId)!;
        expand.Expand();
        var expanded = expand.GetExpandCollapseState();
        expand.Collapse();
        var toggle = (IWindowsToggleProvider)WindowsPatternAdapters.GetProvider(node, WindowsPatternForwardingFixtures.TogglePatternId)!;
        toggle.Toggle();
        var item = (IWindowsSelectionItemProvider)WindowsPatternAdapters.GetProvider(node, WindowsPatternForwardingFixtures.SelectionItemPatternId)!;
        item.Select();
        item.AddToSelection();
        item.RemoveFromSelection();
        var selection = (IWindowsSelectionProvider)WindowsPatternAdapters.GetProvider(node, SelectionPatternId)!;

        await Assert.That(expanded).IsEqualTo((int)ExpandCollapseState.Expanded);
        await Assert.That(expand.GetExpandCollapseState()).IsEqualTo((int)ExpandCollapseState.Collapsed);
        await Assert.That(toggle.GetToggleState()).IsEqualTo((int)ToggleState.On);
        await Assert.That(string.Join(',', peer.Calls)).IsEqualTo("Invoke,Expand,Collapse,Toggle,Select,AddToSelection,RemoveFromSelection");
        await Assert.That(item.ReadIsSelected()).IsTrue();
        await Assert.That(item.GetSelectionContainer()).IsNull();
        await Assert.That(selection.ReadCanSelectMultiple()).IsTrue();
        await Assert.That(selection.ReadIsSelectionRequired()).IsTrue();
        await Assert.That(selection.GetSelection().Length).IsEqualTo(1);
    }

    /// <summary>Checks a selection container that is itself a peer, and one that no ancestor offers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task SelectionContainer_IsThePeerOrAnAncestor()
    {
        using var context = new WindowsAutomationContext(new AvaloniaWindow());
        var container = new EveryPatternPeer(new());
        var peer = new EveryPatternPeer(new()) { Container = container };
        var item = (IWindowsSelectionItemProvider)WindowsPatternAdapters.GetProvider(context.Node(peer), WindowsPatternForwardingFixtures.SelectionItemPatternId)!;

        await Assert.That(item.GetSelectionContainer()).IsSameReferenceAs(context.Node(container));

        peer.Container = new DetachedSelection();
        await Assert.That(item.GetSelectionContainer).Throws<InvalidOperationException>();
    }

    /// <summary>Checks a plain control offers none of the patterns.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task PlainControl_OffersNoPatterns()
    {
        using var context = new WindowsAutomationContext(new AvaloniaWindow());
        var node = context.Node(ControlAutomationPeer.CreatePeerForElement(new()));
        int[] patterns =
        [
            WindowsPatternForwardingFixtures.InvokePatternId, SelectionPatternId, WindowsPatternForwardingFixtures.ValuePatternId, WindowsPatternForwardingFixtures.RangeValuePatternId,
            ScrollPatternId,
            ExpandCollapsePatternId, WindowsPatternForwardingFixtures.SelectionItemPatternId, WindowsPatternForwardingFixtures.TogglePatternId,
            WindowsPatternForwardingFixtures.WindowPatternId, UnknownPatternId,
        ];
        foreach (var pattern in patterns)
        {
            await Assert.That(WindowsPatternAdapters.GetProvider(node, pattern)).IsNull();
        }
    }

    /// <summary>Checks the window pattern reads and changes the window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task WindowPattern_ReadsAndChangesTheWindow()
    {
        const int minimized = 2;
        const int ready = 2;
        const int blocked = 3;
        var window = new AvaloniaWindow();
        window.Show();
        using var context = new WindowsAutomationContext(window);
        var provider = (IWindowsWindowProvider)WindowsPatternAdapters.GetProvider(context.RootNode, WindowsPatternForwardingFixtures.WindowPatternId)!;

        Gen.Int[0, minimized].Sample(
            state =>
            {
                provider.SetVisualState(state);
                return provider.GetWindowVisualState() == state;
            },
            threads: 1);
        await Assert.That(() => provider.SetVisualState(blocked)).Throws<Exception>();
        window.WindowState = global::Avalonia.Controls.WindowState.FullScreen;
        await Assert.That(provider.GetWindowVisualState).Throws<InvalidOperationException>();
        await Assert.That(provider.ReadCanMaximize()).IsEqualTo(window.CanMaximize);
        await Assert.That(provider.ReadCanMinimize()).IsEqualTo(window.CanMinimize);
        await Assert.That(provider.ReadIsModal()).IsFalse();
        await Assert.That(provider.ReadIsTopmost()).IsFalse();
        await Assert.That(provider.GetWindowInteractionState()).IsEqualTo(ready);
        window.IsEnabled = false;
        await Assert.That(provider.GetWindowInteractionState()).IsEqualTo(blocked);
        await Assert.That(() => provider.WaitForInputIdle(-1)).Throws<ArgumentOutOfRangeException>();
        var closed = false;
        window.Closed += (_, _) => closed = true;
        provider.Close();
        await Assert.That(closed).IsTrue();
    }
}
