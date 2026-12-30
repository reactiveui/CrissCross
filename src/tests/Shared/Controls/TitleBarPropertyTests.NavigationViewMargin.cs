// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using AutoSuggestBox = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBox;
using BreadcrumbBar = CrissCross.Reactive.WinUI.UI.Controls.BreadcrumbBar;
using Button = Microsoft.UI.Xaml.Controls.Button;
using NavigationView = CrissCross.Reactive.WinUI.UI.Controls.NavigationView;
using NavigationViewPaneDisplayMode = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewPaneDisplayMode;
using TitleBar = CrissCross.Reactive.WinUI.UI.Controls.TitleBar;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using AutoSuggestBox = CrissCross.WinUI.UI.Controls.AutoSuggestBox;
using BreadcrumbBar = CrissCross.WinUI.UI.Controls.BreadcrumbBar;
using Button = Microsoft.UI.Xaml.Controls.Button;
using NavigationView = CrissCross.WinUI.UI.Controls.NavigationView;
using NavigationViewPaneDisplayMode = CrissCross.WinUI.UI.Controls.NavigationViewPaneDisplayMode;
using TitleBar = CrissCross.WinUI.UI.Controls.TitleBar;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Controls;
using CrissCross.Reactive.WPF.UI.Controls;
using Button = System.Windows.Controls.Button;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Controls;
using CrissCross.WPF.UI.Controls;
using Button = System.Windows.Controls.Button;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>TitleBar</c>.</summary>
public sealed partial class TitleBarPropertyTests
{
    /// <summary>The margin of a search box moved below a title bar, on three sides.</summary>
    private const double SearchSide = 8D;

    /// <summary>The margin below a moved search box.</summary>
    private const double SearchBottom = 16D;

    /// <summary>The room left above the frame for a title bar.</summary>
    private const double TitleHeight = 50D;

    /// <summary>The room left beside a title bar for the pane button.</summary>
    private const double PaneButtonWidth = 35D;

    /// <summary>Verifies a title bar makes room above the frame and moves a search box that has no margin of its own.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TitleBar_SetsAndClearsTheMargins()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Bool, Gen.Int[0, 2], Gen.Bool, Drawn.Of).Sample(
                static (boxFirst, box, replaced) =>
                {
                    var own = new Thickness(box - 1);
                    var search = box == 0 ? null : new AutoSuggestBox { Margin = own };
                    using var view = new NavigationView();
                    if (boxFirst)
                    {
                        view.AutoSuggestBox = search;
                    }

                    var bar = new TitleBar();
                    view.TitleBar = bar;
                    if (!boxFirst)
                    {
                        view.AutoSuggestBox = search;
                    }

                    if (replaced)
                    {
                        bar = new();
                        view.TitleBar = bar;
                    }

                    var unmarked = box == 1;
                    Thickness moved = new(SearchSide, SearchSide, SearchSide, SearchBottom);
                    var set = view.FrameMargin == new Thickness(0, TitleHeight, 0, 0)
                        && bar.Margin == new Thickness(PaneButtonWidth, 0, 0, 0)
                        && (search is null || search.Margin == (unmarked ? moved : own));

                    view.TitleBar = null;
                    return set
                        && view.FrameMargin == default(Thickness)
                        && bar.Margin == default(Thickness)
                        && (search is null || search.Margin == own);
                },
                threads: 1);
            return true;
        }
    }
}
