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

/// <summary>Checks <c>CardColor</c>.</summary>
public sealed partial class CardColorPropertyTests
{
    /// <summary>Verifies the card colors build their brush from the color or brush.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CardColor_Hooks_BuildTheBrush() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ProbeCardColor(),
            UiValues.AnyColor,
            static (card, color) =>
            {
                var brush = new SolidColorBrush(color);
                card.Brush = brush;
                card.FromBrush();
                var fromBrush = ReferenceEquals(card.CardBrush, brush);
                card.Color = color;
                card.FromColor();
                card.FromSubtitle();
                return fromBrush && ((SolidColorBrush)card.CardBrush).Color == color;
            })).IsTrue();

    /// <summary>A card color.</summary>
    [DebuggerDisplay("ProbeCardColor: {Color}")]
    private sealed class ProbeCardColor : Ui.CardColor
    {
        /// <summary>Applies the brush.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void FromBrush() => OnBrushPropertyChanged();

        /// <summary>Applies the color.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void FromColor() => OnColorPropertyChanged();

        /// <summary>Applies the subtitle.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void FromSubtitle() => OnSubtitlePropertyChanged();
    }
}
