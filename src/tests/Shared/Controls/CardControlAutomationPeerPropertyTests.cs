// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.AutomationPeers;
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using SystemText = Microsoft.UI.Xaml.Controls.TextBlock;
using TextBlock = CrissCross.Reactive.WinUI.UI.Controls.TextBlock;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.AutomationPeers;
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using SystemText = Microsoft.UI.Xaml.Controls.TextBlock;
using TextBlock = CrissCross.WinUI.UI.Controls.TextBlock;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using CrissCross.Reactive.WPF.UI.AutomationPeers;
using CrissCross.Reactive.WPF.UI.Controls;
using SystemText = System.Windows.Controls.TextBlock;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using CrissCross.WPF.UI.AutomationPeers;
using CrissCross.WPF.UI.Controls;
using SystemText = System.Windows.Controls.TextBlock;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks what a card control tells assistive technology.</summary>
public sealed partial class CardControlAutomationPeerPropertyTests
{
    /// <summary>Verifies the name comes from the card, then from its header.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Name_PrefersTheCardThenTheHeader()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Char['a', 'z'].Array[1, 8], Gen.Char['A', 'Z'].Array[1, 8], Drawn.Of).Sample(
                static (own, header) =>
                {
                    var name = new string(own);
                    var title = new string(header);
                    var named = new CardControl { Header = title };
                    AutomationProperties.SetName(named, name);
                    var element = new SystemText();
                    AutomationProperties.SetName(element, title);
                    return new CardControlAutomationPeer(named).GetName() == name
                        && new CardControlAutomationPeer(new() { Header = title }).GetName() == title
                        && new CardControlAutomationPeer(new() { Header = element }).GetName() == title;
                },
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies a header that is an element labels the card.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LabeledBy_IsTheHeaderElement()
    {
        var labelled = new CardControlAutomationPeer(new() { Header = new SystemText() });
        var plain = new CardControlAutomationPeer(new() { Header = "text" });
        await Assert.That(labelled.GetLabeledBy() is not null && plain.GetLabeledBy() is null).IsTrue();
    }
}
