// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using Windows.UI;
using FontIcon = CrissCross.Reactive.WinUI.UI.Controls.FontIcon;
using Image = CrissCross.Reactive.WinUI.UI.Controls.Image;
using ImageIcon = CrissCross.Reactive.WinUI.UI.Controls.ImageIcon;
using ListView = CrissCross.Reactive.WinUI.UI.Controls.ListView;
using PersonPicture = CrissCross.Reactive.WinUI.UI.Controls.PersonPicture;
using Photo = Microsoft.UI.Xaml.Controls.Image;
using Size = Windows.Foundation.Size;
using SymbolIconSource = CrissCross.Reactive.WinUI.UI.Controls.SymbolIconSource;
using TextBlock = CrissCross.Reactive.WinUI.UI.Controls.TextBlock;
using TreeView = CrissCross.Reactive.WinUI.UI.Controls.TreeView;
using TreeViewItem = CrissCross.Reactive.WinUI.UI.Controls.TreeViewItem;
using Ui = CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using Windows.UI;
using FontIcon = CrissCross.WinUI.UI.Controls.FontIcon;
using Image = CrissCross.WinUI.UI.Controls.Image;
using ImageIcon = CrissCross.WinUI.UI.Controls.ImageIcon;
using ListView = CrissCross.WinUI.UI.Controls.ListView;
using PersonPicture = CrissCross.WinUI.UI.Controls.PersonPicture;
using Photo = Microsoft.UI.Xaml.Controls.Image;
using Size = Windows.Foundation.Size;
using SymbolIconSource = CrissCross.WinUI.UI.Controls.SymbolIconSource;
using TextBlock = CrissCross.WinUI.UI.Controls.TextBlock;
using TreeView = CrissCross.WinUI.UI.Controls.TreeView;
using TreeViewItem = CrissCross.WinUI.UI.Controls.TreeViewItem;
using Ui = CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;
using Photo = System.Windows.Controls.Image;
using Ui = CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;
using Photo = System.Windows.Controls.Image;
using Ui = CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>PersonPicture</c>.</summary>
public sealed partial class PersonPicturePropertyTests
{
    /// <summary>The largest number of values in one sample.</summary>
    internal const int Most = 6;

    /// <summary>Verifies each control creates its own automation peer.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutomationPeers_DescribeTheirControls()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.String[Gen.Char.AlphaNumeric, 0, Most].Sample(
                static name =>
                {
                    var card = new ProbeCard { Content = name };
                    var picture = new Ui.PersonPicture { DisplayName = name };
                    var peer = new ProbePicturePeer(picture);
                    return ReferenceEquals(card.Peer().Owner, card) && peer.Kind() == AutomationControlType.Text
                        && peer.Name() == nameof(Ui.PersonPicture) && ReferenceEquals(peer.Owner, picture);
                },
                iter: 10,
                threads: 1);
            return true;
        }
    }

    /// <summary>A card control.</summary>
    [DebuggerDisplay("ProbeCard: {Content}")]
    private sealed class ProbeCard : Ui.CardControl
    {
        /// <summary>Creates the peer.</summary>
        /// <returns>The peer.</returns>
        internal FrameworkElementAutomationPeer Peer() => (FrameworkElementAutomationPeer)OnCreateAutomationPeer();
    }

    /// <summary>A picture peer.</summary>
    /// <param name="owner">The picture.</param>
    private sealed class ProbePicturePeer(Ui.PersonPicture owner) : Ui.PersonPictureAutomationPeer(owner)
    {
        /// <summary>Gets the control type.</summary>
        /// <returns>The type.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal AutomationControlType Kind() => GetAutomationControlTypeCore();

        /// <summary>Gets the class name.</summary>
        /// <returns>The name.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal string Name() => GetClassNameCore();
    }
}
