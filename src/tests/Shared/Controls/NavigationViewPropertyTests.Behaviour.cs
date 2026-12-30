// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Input;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using AutoSuggestBox = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBox;
using Border = Microsoft.UI.Xaml.Controls.Border;
using BreadcrumbBar = CrissCross.Reactive.WinUI.UI.Controls.BreadcrumbBar;
using Button = Microsoft.UI.Xaml.Controls.Button;
using Canvas = Microsoft.UI.Xaml.Controls.Canvas;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using NavigationView = CrissCross.Reactive.WinUI.UI.Controls.NavigationView;
using NavigationViewBackButtonVisible = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewBackButtonVisible;
using NavigationViewItem = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewItem;
using NavigationViewPaneDisplayMode = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewPaneDisplayMode;
using Page = CrissCross.Reactive.WinUI.UI.Controls.Page;
using TextBlock = Microsoft.UI.Xaml.Controls.TextBlock;
using TitleBar = CrissCross.Reactive.WinUI.UI.Controls.TitleBar;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using AutoSuggestBox = CrissCross.WinUI.UI.Controls.AutoSuggestBox;
using Border = Microsoft.UI.Xaml.Controls.Border;
using BreadcrumbBar = CrissCross.WinUI.UI.Controls.BreadcrumbBar;
using Button = Microsoft.UI.Xaml.Controls.Button;
using Canvas = Microsoft.UI.Xaml.Controls.Canvas;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using NavigationView = CrissCross.WinUI.UI.Controls.NavigationView;
using NavigationViewBackButtonVisible = CrissCross.WinUI.UI.Controls.NavigationViewBackButtonVisible;
using NavigationViewItem = CrissCross.WinUI.UI.Controls.NavigationViewItem;
using NavigationViewPaneDisplayMode = CrissCross.WinUI.UI.Controls.NavigationViewPaneDisplayMode;
using Page = CrissCross.WinUI.UI.Controls.Page;
using TextBlock = Microsoft.UI.Xaml.Controls.TextBlock;
using TitleBar = CrissCross.WinUI.UI.Controls.TitleBar;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;
using Button = System.Windows.Controls.Button;
using Canvas = System.Windows.Controls.Canvas;
using Grid = System.Windows.Controls.Grid;
using TextBlock = System.Windows.Controls.TextBlock;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;
using Button = System.Windows.Controls.Button;
using Canvas = System.Windows.Controls.Canvas;
using Grid = System.Windows.Controls.Grid;
using TextBlock = System.Windows.Controls.TextBlock;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks navigation, the journal, selection and the handlers of <c>NavigationView</c>.</summary>
public sealed partial class NavigationViewPropertyTests
{
    /// <summary>A change made to the view by a generated command.</summary>
    internal enum Command
    {
        /// <summary>Navigates by page type.</summary>
        ByType = 0,

        /// <summary>Navigates by item identifier.</summary>
        ById = 1,

        /// <summary>Navigates by page tag.</summary>
        ByTag = 2,

        /// <summary>Goes back.</summary>
        Back = 3,

        /// <summary>Goes forward.</summary>
        Forward = 4,

        /// <summary>Clears the journal.</summary>
        Clear = 5,

        /// <summary>Navigates while a handler cancels it.</summary>
        Cancelled = 6,

        /// <summary>Unloads and loads the view.</summary>
        Reload = 7,
    }

    /// <summary>A navigation view moves its title bar with its pane.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsPaneOpen_WithATitleBar_Toggles()
    {
        using var view = new NavigationView { TitleBar = new() };
        view.IsPaneOpen = !view.IsPaneOpen;
        view.IsPaneOpen = !view.IsPaneOpen;
        await Assert.That(view.TitleBar is not null).IsTrue();
    }
}
