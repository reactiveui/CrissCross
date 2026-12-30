// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;
using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Serialization;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Configuration;
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Storage;
using CrissCross.Reactive.WinUI.UI.UIExtensions;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Image = CrissCross.Reactive.WinUI.UI.Controls.Image;
using ImageIcon = CrissCross.Reactive.WinUI.UI.Controls.ImageIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Configuration;
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Storage;
using CrissCross.WinUI.UI.UIExtensions;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Image = CrissCross.WinUI.UI.Controls.Image;
using ImageIcon = CrissCross.WinUI.UI.Controls.ImageIcon;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Configuration;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Storage;
using CrissCross.Reactive.WPF.UI.UIExtensions;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Configuration;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Storage;
using CrissCross.WPF.UI.UIExtensions;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>DataPager</c>.</summary>
public sealed partial class DataPagerPropertyTests
{
    /// <summary>Every page command is off while there is nothing to page.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DataPager_WithoutPagesOffersNoCommands()
    {
        var pager = new DataPager { PaginationState = null };
        await Assert.That(!pager.FirstPageCommand.CanExecute(null)
            && !pager.PreviousPageCommand.CanExecute(null)
            && !pager.NextPageCommand.CanExecute(null)
            && !pager.LastPageCommand.CanExecute(null)).IsTrue();
    }
}
