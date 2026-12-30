// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks which parts of a shown title bar are visible.</summary>
public sealed partial class TitleBarTests
{
    /// <summary>Each button follows the property that shows it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowProperties_ShowAndHideTheTemplateButtons()
    {
        var bar = new TitleBar();
        var seen = string.Empty;

        await TestWindow.Show(bar, () =>
        {
            ShowButtons(bar, true);
            var shown = Buttons(bar);
            ShowButtons(bar, false);
            seen = $"{shown}|{Buttons(bar)}";
        });

        await Assert.That(seen).IsEqualTo(
            "Visible Visible Visible Visible|Collapsed Collapsed Collapsed Collapsed");
    }

    /// <summary>The title area appears for an icon or for custom content, and is hidden without them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TitleArea_AppearsForAnIconOrContent()
    {
        var bar = new TitleBar { Title = null! };
        var seen = string.Empty;

        await TestWindow.Show(bar, () =>
        {
            var area = TestWindow.Find<FrameworkElement>(bar, "TitleStackPanel")!;
            var empty = area.Visibility;
            bar.Icon = new SymbolIcon { Symbol = SymbolRegular.Home24 };
            var icon = area.Visibility;
            bar.Icon = null;
            bar.TitleContent = new Microsoft.UI.Xaml.Controls.TextBlock { Text = "custom" };
            seen = $"{empty} {icon} {area.Visibility}";
        });

        await Assert.That(seen).IsEqualTo("Collapsed Visible Visible");
    }

    /// <summary>Shows or hides all four buttons.</summary>
    /// <param name="bar">The title bar.</param>
    /// <param name="show">Whether they are shown.</param>
    private static void ShowButtons(TitleBar bar, bool show)
    {
        bar.ShowClose = show;
        bar.ShowHelp = show;
        bar.ShowMaximize = show;
        bar.ShowMinimize = show;
    }

    /// <summary>Reads the visibility of the template buttons.</summary>
    /// <param name="bar">The title bar.</param>
    /// <returns>The visibility of the close, help, maximize and minimize buttons.</returns>
    private static string Buttons(TitleBar bar)
    {
        var close = TestWindow.Find<TitleBarButton>(bar, "PART_CloseButton")!.Visibility;
        var help = TestWindow.Find<TitleBarButton>(bar, "PART_HelpButton")!.Visibility;
        var maximize = TestWindow.Find<TitleBarButton>(bar, "PART_MaximizeButton")!.Visibility;
        var minimize = TestWindow.Find<TitleBarButton>(bar, "PART_MinimizeButton")!.Visibility;
        return $"{close} {help} {maximize} {minimize}";
    }
}
