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

/// <summary>Tests for <c>RichTextBoxAutomationPeer</c>.</summary>
public sealed partial class RichTextBoxAutomationPeerPropertyTests
{
    /// <summary>Checks a text range is asked only of an element inside the same document.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task RangeFromChild_RefusesElementsOutsideTheDocument()
    {
        var editor = new RichTextBox { Text = "<table><tr><td>held</td></tr></table>" };
        var other = new RichTextBox { Text = "<table><tr><td>other</td></tr></table>" };
        using var context = SilentAutomationCalls.Context(new() { Content = editor });
        using var elsewhere = SilentAutomationCalls.Context(new());
        var peer = new RichTextBoxAutomationPeer(editor);
        var provider = (IWindowsTextProvider)context.Node(peer).GetPatternProvider(TextPatternId)!;
        IWindowsRawElementProviderSimple[] outside =
        [
            new ForeignProvider(),
            elsewhere.Node(peer),
            context.Node(new PlainPeer()),
            context.Node(new RichTextBoxAutomationPeer(other).GetChildren()[0]),
        ];

        Gen.Int[0, outside.Length - 1].Sample(
            index =>
            {
                try
                {
                    _ = provider.RangeFromChild(outside[index]);
                    return false;
                }
                catch (WindowsAutomationException error) when (error.InnerException is ArgumentException)
                {
                    return true;
                }
            },
            iter: Samples,
            threads: 1);

        await Assert.That(provider.RangeFromChild(context.Node(peer.GetChildren()[0])).GetText(-1)).Contains("held");
    }
}
