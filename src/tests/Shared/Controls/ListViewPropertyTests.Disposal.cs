// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using GridView = Microsoft.UI.Xaml.Controls.GridView;
using ListView = CrissCross.Reactive.WinUI.UI.Controls.ListView;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using GridView = Microsoft.UI.Xaml.Controls.GridView;
using ListView = CrissCross.WinUI.UI.Controls.ListView;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI.Controls;
using GridView = System.Windows.Controls.GridView;
using ListView = CrissCross.Reactive.WPF.UI.Controls.ListView;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI.Controls;
using GridView = System.Windows.Controls.GridView;
using ListView = CrissCross.WPF.UI.Controls.ListView;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks how <c>ListView</c> is disposed.</summary>
public sealed partial class ListViewPropertyTests
{
    /// <summary>A list that never loaded can be disposed, and a derived list may dispose without managed state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_BeforeLoadingAndFromAFinalizerDoesNothing()
    {
        new ListView().Dispose();
        using var derived = new FinalizedListView();
        derived.DisposeAsAFinalizerWould();
        await Assert.That(derived.ViewState == ListViewViewState.Default).IsTrue();
    }

    /// <summary>A list that disposes the way a finalizer does.</summary>
    private sealed class FinalizedListView : ListView
    {
        /// <summary>Disposes without releasing managed state.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void DisposeAsAFinalizerWould() => Dispose(false);
    }
}
