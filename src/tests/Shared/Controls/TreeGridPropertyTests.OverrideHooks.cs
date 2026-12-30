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

/// <summary>Checks <c>TreeGrid</c>.</summary>
public sealed partial class TreeGridPropertyTests
{
    /// <summary>The largest number of values in one sample.</summary>
    internal const int Most = 6;

    /// <summary>Verifies the tree grid hooks and column bounds hooks can be extended.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GridHooks_AreCalled()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Int[1, Most].Array[1, Most].Sample(
                static widths =>
                {
                    var column = new ProbeColumn();
                    var expected = 0;
                    var last = column.MinWidth;
                    foreach (var width in widths)
                    {
                        column.MinWidth = width;
                        expected += DoubleComparison.AreClose(last, width) ? 0 : 1;
                        last = width;
                    }

                    var grid = new ProbeTreeGrid();
                    grid.Changed();
                    var header = new ProbeHeader();
                    header.Titled();
                    column.MaxWidth = last;
                    return column.Changes >= expected && grid.Calls == 1 + 1 && header.Calls == 1;
                },
                iter: 20,
                threads: 1);
            return true;
        }
    }

    /// <summary>A column counting bound changes.</summary>
    [DebuggerDisplay("ProbeColumn: {MinWidth}")]
    private sealed class ProbeColumn : Ui.GridViewColumn
    {
        /// <summary>Gets the number of changes.</summary>
        internal int Changes { get; private set; }

        /// <inheritdoc/>
        protected override void OnMinWidthChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnMinWidthChanged(e);
            Changes++;
        }

        /// <inheritdoc/>
        protected override void OnMaxWidthChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnMaxWidthChanged(e);
            Changes++;
        }
    }

    /// <summary>A tree grid counting hooks.</summary>
    [DebuggerDisplay("ProbeTreeGrid")]
    private sealed class ProbeTreeGrid : Ui.TreeGrid
    {
        /// <summary>Gets the number of calls.</summary>
        internal int Calls { get; private set; }

        /// <summary>Reports both changes.</summary>
        internal void Changed()
        {
            OnContentChanged();
            OnHeadersChanged();
        }

        /// <inheritdoc/>
        protected override void OnContentChanged()
        {
            base.OnContentChanged();
            Calls++;
        }

        /// <inheritdoc/>
        protected override void OnHeadersChanged()
        {
            base.OnHeadersChanged();
            Calls++;
        }
    }

    /// <summary>A tree grid header counting hooks.</summary>
    [DebuggerDisplay("ProbeHeader: {Title}")]
    private sealed class ProbeHeader : Ui.TreeGridHeader
    {
        /// <summary>Gets the number of calls.</summary>
        internal int Calls { get; private set; }

        /// <summary>Reports a title change.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Titled() => OnTitleChanged();

        /// <inheritdoc/>
        protected override void OnTitleChanged()
        {
            base.OnTitleChanged();
            Calls++;
        }
    }
}
