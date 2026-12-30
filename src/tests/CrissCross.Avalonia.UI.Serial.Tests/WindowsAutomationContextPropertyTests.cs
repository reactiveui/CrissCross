// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif
using static CrissCross.Avalonia.UI.Tests.WindowsAutomationEdgePropertyFixtures;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>WindowsAutomationContext</c>.</summary>
public sealed partial class WindowsAutomationContextPropertyTests
{
    /// <summary>Checks a peer with no patterns answers nothing for their properties, and a peer with them answers its values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    [Cultures]
    public async Task PatternProperties_AreAnsweredOnlyByAPeerWithThePattern()
    {
        using var context = SilentAutomationCalls.Context(new());
        var bare = context.Node(new PlainPeer());
        var full = context.Node(new FullPeer());

        Gen.Int[FirstProperty, LastProperty].Sample(
            identifier =>
            {
                var expected = Expected(identifier);
                return expected is null || (bare.GetPropertyValue(identifier) is null or false && Equals(full.GetPropertyValue(identifier), expected));
            },
            iter: Samples,
            threads: 1);

        for (var identifier = FirstProperty; identifier <= LastProperty; identifier++)
        {
            var expected = Expected(identifier);
            if (expected is null)
            {
                _ = bare.GetPropertyValue(identifier);
                continue;
            }

            await Assert.That(bare.GetPropertyValue(identifier) is null or false).IsTrue();
            await Assert.That(full.GetPropertyValue(identifier)).IsEqualTo(expected);
        }

        await Assert.That(full.GetPropertyValue(LastProperty)).IsNull();
    }

    /// <summary>Checks every control type has an identifier, and a type which is not known is custom.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    [Cultures]
    public async Task ControlTypes_HaveAnIdentifier()
    {
        using var context = SilentAutomationCalls.Context(new());

        Gen.Enum<AutomationControlType>().Sample(
            type => context.Node(new PlainPeer { Type = type }).GetPropertyValue(ControlTypeProperty) is >= FirstControl and <= LastControl,
            iter: Samples,
            threads: 1);

        await Assert.That(context.Node(new PlainPeer { Type = (AutomationControlType)Unknown }).GetPropertyValue(ControlTypeProperty)).IsEqualTo(Custom);
    }

    /// <summary>Checks moving from a peer which its parent does not list, or in no known direction, goes nowhere.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task Navigation_GoesNowhereWithoutAPlace()
    {
        using var context = SilentAutomationCalls.Context(new());
        var orphan = context.Node(new PlainPeer { Parent = new PlainPeer() });

        Gen.Enum<WindowsNavigateDirection>().Sample(
            direction => orphan.Navigate(direction) is null == (direction != WindowsNavigateDirection.Parent),
            iter: Samples,
            threads: 1);

        await Assert.That(orphan.Navigate((WindowsNavigateDirection)Unknown)).IsNull();
    }

    /// <summary>Checks a property change is converted to what Windows reads.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task PropertyChanges_AreConverted()
    {
        List<object?> sent = [];
        using var context = new WindowsAutomationContext(new())
        {
            Calls = new() { RaisePropertyChanged = (_, _, _, value) => sent.Add(value), RaiseEvent = static (_, _) => { }, RaiseChildrenChanged = static _ => { } },
        };
        var peer = new PlainPeer();
        _ = context.Node(peer);

        Gen.Int[0, 1].Sample(
            isRectangle =>
            {
                sent.Clear();
                object value = isRectangle == 1 ? default(global::Avalonia.Rect) : AutomationLandmarkType.Main;
                peer.RaisePropertyChangedEvent(AutomationElementIdentifiers.NameProperty, null, value);
                return sent.Count == 1 && (isRectangle == 1 ? sent[0] is double[] { Length: > 0 } : sent[0] is int);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(sent.Count).IsEqualTo(1);
    }

    /// <summary>Checks a selection container which only a grandparent provides is found.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task SelectionContainer_IsFoundAboveTheParent()
    {
        using var context = SilentAutomationCalls.Context(new());

        Gen.Int[0, FirstPattern % Unknown].Sample(
            between =>
            {
                var selection = new SeparateSelection();
                var container = new ComposedPeer(selection);
                AutomationPeer parent = container;
                for (var level = 0; level < between; level++)
                {
                    parent = new PlainPeer { Parent = parent };
                }

                var item = new ItemPeer(selection) { Parent = parent };
                var provider = (IWindowsSelectionItemProvider)context.Node(item).GetPatternProvider(SelectionItemPatternId)!;
                return ReferenceEquals(provider.GetSelectionContainer(), context.Node(container));
            },
            iter: Samples,
            threads: 1);

        var stray = (IWindowsSelectionItemProvider)context.Node(new ItemPeer(new SeparateSelection())).GetPatternProvider(SelectionItemPatternId)!;
        await Assert.That(() => stray.GetSelectionContainer()).Throws<InvalidOperationException>();
    }

    /// <summary>Checks the pattern a peer is asked for is given only when it has one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task Patterns_AreGivenOnlyToPeersWithThem()
    {
        using var context = SilentAutomationCalls.Context(new());
        var bare = context.Node(new PlainPeer());

        Gen.Int[FirstPattern, LastPattern].Sample(
            identifier => identifier == AlwaysGivenPattern || bare.GetPatternProvider(identifier) is null,
            iter: Samples,
            threads: 1);

        await Assert.That(bare.GetPatternProvider(TextPatternId)).IsNull();
    }

    /// <summary>Checks a window is registered only where automation is supported, and its handle and focus are read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task Registration_NeedsWindowsAndItsHandle()
    {
        Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (isWindows, isNative) =>
            {
                var handle = new PlatformHandle(Handle, isNative ? "HWND" : "XID");
                try
                {
                    using var registration = RichTextWindowsAutomation.Enable(new(), isWindows, handle);
                    return isWindows && isNative;
                }
                catch (NotSupportedException)
                {
                    return !(isWindows && isNative);
                }
            },
            iter: Samples,
            threads: 1);

        var window = new Window();
        await Assert.That(() => RichTextWindowsAutomation.Enable(window, true, null)).Throws<PlatformNotSupportedException>();
        RichTextWindowsAutomation.ReportUnavailable(window);
        Dispatcher.UIThread.RunJobs();
        using var context = SilentAutomationCalls.Context(window);

        await Assert.That(WindowsAutomationContext.ReadHandle(new PlatformHandle(Handle, "HWND"))).IsEqualTo(Handle);
        await Assert.That(WindowsAutomationContext.ReadHandle(null)).IsEqualTo(0);
        await Assert.That(WindowsAutomationContext.FocusedControl(null)).IsNull();
        await Assert.That(context.GetFocus()).IsNull();
        await Assert.That(context.FromPoint(-Unknown, -Unknown)).IsNull();
    }
}
