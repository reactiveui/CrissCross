// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using Border = Microsoft.UI.Xaml.Controls.Border;
using ListBox = Microsoft.UI.Xaml.Controls.ListBox;
using ScrollViewer = Microsoft.UI.Xaml.Controls.ScrollViewer;
using Size = Windows.Foundation.Size;
using TreeView = CrissCross.Reactive.WinUI.UI.Controls.TreeView;
using TreeViewItem = Microsoft.UI.Xaml.Controls.TreeViewItem;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using Border = Microsoft.UI.Xaml.Controls.Border;
using ListBox = Microsoft.UI.Xaml.Controls.ListBox;
using ScrollViewer = Microsoft.UI.Xaml.Controls.ScrollViewer;
using Size = Windows.Foundation.Size;
using TreeView = CrissCross.WinUI.UI.Controls.TreeView;
using TreeViewItem = Microsoft.UI.Xaml.Controls.TreeViewItem;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using CrissCross.Reactive.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;
using ListBox = System.Windows.Controls.ListBox;
using ScrollViewer = System.Windows.Controls.ScrollViewer;
using Size = System.Windows.Size;
using TreeViewItem = System.Windows.Controls.TreeViewItem;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using CrissCross.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;
using ListBox = System.Windows.Controls.ListBox;
using ScrollViewer = System.Windows.Controls.ScrollViewer;
using Size = System.Windows.Size;
using TreeViewItem = System.Windows.Controls.TreeViewItem;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>VirtualizingWrapPanel</c> inside grouped lists.</summary>
public sealed partial class VirtualizingWrapPanelPropertyTests
{
    /// <summary>Verifies the orientation setting means nothing on other objects.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Orientation_OnAnotherObject_DoesNothing()
    {
        var other = new Border();
        other.SetValue(VirtualizingWrapPanel.OrientationProperty, Orientation.Horizontal);
        await Assert.That(other.Child is null).IsTrue();
    }
}
