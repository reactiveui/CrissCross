// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Border = Microsoft.UI.Xaml.Controls.Border;
using NavigationView = CrissCross.Reactive.WinUI.UI.Controls.NavigationView;
using NavigationViewItem = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewItem;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Border = Microsoft.UI.Xaml.Controls.Border;
using NavigationView = CrissCross.WinUI.UI.Controls.NavigationView;
using NavigationViewItem = CrissCross.WinUI.UI.Controls.NavigationViewItem;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the targets an item can name.</summary>
public sealed partial class NavigationViewItemPropertyTests
{
    /// <summary>An item made with a tag keeps it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Tags_ComeFromTheArgument()
    {
        using var named = new NavigationViewItem("name", "tag", typeof(Border));
        await Assert.That(named.TargetPageTag == "tag").IsTrue();
    }
}
