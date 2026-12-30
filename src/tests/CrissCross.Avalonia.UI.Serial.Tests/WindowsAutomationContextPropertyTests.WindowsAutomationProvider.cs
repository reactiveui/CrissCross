// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.Versioning;
using System.Text;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif
using static CrissCross.Avalonia.UI.Tests.WindowsAutomationProviderPropertyFixtures;
using Peer = CrissCross.Avalonia.UI.Tests.WindowsPatternForwardingFixtures.EveryPatternPeer;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>WindowsAutomationContext</c>.</summary>
public sealed partial class WindowsAutomationContextPropertyTests
{
    /// <summary>Checks every pattern of a peer passes calls on and reads its answers back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task Patterns_PassOnToThePeer()
    {
        Gen.Select(Gen.String, Gen.Double, Gen.Double, Gen.Double, Gen.Bool, Gen.Int[0, (int)ScrollAmount.SmallIncrement], Drawn.Of).Sample(
            static (text, number, across, down, expands, amount) =>
            {
                using var context = SilentAutomationCalls.Context(new());
                var peer = new Peer(new());
                var node = context.Node(peer);
                return ReadsValues(node, peer, text, number)
                    && Scrolls(node, peer, amount, across, down)
                    && Acts(node, peer, expands);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(new Peer(new()).Calls).IsEmpty();
    }

    /// <summary>Checks a table of any size is walked, addressed and read as it was written.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    [Cultures]
    public async Task Table_IsReadAsItWasWritten()
    {
        Gen.Select(Gen.Int[2, LargestTable], Gen.Int[2, LargestTable], Drawn.Of).Sample(
            Reads,
            iter: Samples,
            threads: 1);

        await Assert.That(Reads(LargestTable, LargestTable)).IsTrue();
    }

    /// <summary>Checks the window pattern reports and changes the window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task WindowPattern_DescribesTheWindow()
    {
        Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Gen.Bool, Gen.Int[0, Minimized], Drawn.Of).Sample(
            DescribesWindow,
            iter: Samples,
            threads: 1);

        await Assert.That(DescribesWindow(true, false, true, true, 0)).IsTrue();
    }
}
