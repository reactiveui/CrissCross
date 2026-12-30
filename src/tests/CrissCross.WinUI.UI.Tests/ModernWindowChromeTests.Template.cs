// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what a <see cref="ModernWindowChrome"/> takes from its template and its window.</summary>
public sealed partial class ModernWindowChromeTests
{
    /// <summary>The start of a template.</summary>
    private const string TemplateStart =
        "<ControlTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\">";

    /// <summary>The template of the chrome starts the background animation that it declares.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task OnApplyTemplate_WithABackgroundAnimation_StartsIt()
    {
        var chrome = new ModernWindowChrome
        {
            Template = (ControlTemplate)XamlReader.Load(
                $"{TemplateStart}<Border x:Name=\"WindowBorder\"><Border.Resources><Storyboard x:Key=\"BackgroundAnimation\" Duration=\"0:1:0\"/></Border.Resources></Border></ControlTemplate>"),
        };
        var state = ClockState.Stopped;

        await TestWindow.Show(chrome, () =>
        {
            var border = (Microsoft.UI.Xaml.Controls.Border)VisualTreeHelper.GetChild(chrome, 0);
            state = ((Storyboard)border.Resources["BackgroundAnimation"]).GetCurrentState();
        });

        await Assert.That(state).IsNotEqualTo(ClockState.Stopped);
    }

    /// <summary>A template whose animation is something else, or that has no border, is accepted.</summary>
    /// <param name="content">The content of the template.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("<Border x:Name=\"WindowBorder\"><Border.Resources><x:String x:Key=\"BackgroundAnimation\">none</x:String></Border.Resources></Border>")]
    [Arguments("<Grid/>")]
    public async Task OnApplyTemplate_WithoutAnAnimationToStart_IsAccepted(string content)
    {
        var chrome = new ModernWindowChrome { Template = (ControlTemplate)XamlReader.Load($"{TemplateStart}{content}</ControlTemplate>") };
        var children = 0;

        await TestWindow.Show(chrome, () => children = VisualTreeHelper.GetChildrenCount(chrome));

        await Assert.That(children).IsEqualTo(1);
    }

    /// <summary>A click on the open app bar leaves it open, and a click elsewhere closes it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task HandlePress_OnTheOpenAppBar_LeavesItOpen()
    {
        var chrome = new ModernWindowChrome();
        chrome.ShowAppBar(false);
        var seen = string.Empty;

        await TestWindow.Show(chrome, () =>
        {
            var root = (FrameworkElement)VisualTreeHelper.GetChild(chrome, 0);
            ModernWindowChrome.HandlePress(chrome, static _ => new(0D, 0D), false);
            var onTheBar = AppBarState(root);
            ModernWindowChrome.HandlePress(chrome, static _ => new(-1D, -1D), false);
            seen = $"{onTheBar} {AppBarState(root)}";
        });

        await Assert.That(seen).IsEqualTo("AppBarOpen AppBarClosed");
    }

    /// <summary>A window reaches the chrome as the control at its root.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Element_IsTheChrome()
    {
        var chrome = new ModernWindowChrome();

        await Assert.That(((IWindowChrome)chrome).Element).IsSameReferenceAs(chrome);
    }

    /// <summary>Only a chrome that is connected to a window and shown in one has a title bar to color.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task FindTitleBar_NeedsBothWindows()
    {
        var appWindow = OpenedWindows.Track(new Microsoft.UI.Xaml.Window()).AppWindow;

        await Assert.That(ModernWindowChrome.FindTitleBar(null, appWindow)).IsNull();
        await Assert.That(ModernWindowChrome.FindTitleBar(appWindow, null)).IsNull();
        await Assert.That(ModernWindowChrome.FindTitleBar(appWindow, appWindow)).IsNotNull();
    }

    /// <summary>The window buttons are dark in the light theme and light otherwise.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ColorCaptionButtons_FollowsTheTheme()
    {
        var titleBar = OpenedWindows.Track(new Microsoft.UI.Xaml.Window()).AppWindow.TitleBar;

        ModernWindowChrome.ColorCaptionButtons(null, ElementTheme.Light);
        ModernWindowChrome.ColorCaptionButtons(titleBar, ElementTheme.Light);
        var light = titleBar.ButtonForegroundColor;
        ModernWindowChrome.ColorCaptionButtons(titleBar, ElementTheme.Dark);

        await Assert.That(light).IsEqualTo(Microsoft.UI.Colors.Black);
        await Assert.That(titleBar.ButtonForegroundColor).IsEqualTo(Microsoft.UI.Colors.White);
        await Assert.That(titleBar.ButtonBackgroundColor).IsEqualTo(Microsoft.UI.Colors.Transparent);
    }

    /// <summary>The logo stands to the left of the window buttons, where there is a logo and a title bar.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task PlaceLogo_LeavesRoomForTheWindowButtons()
    {
        var titleBar = OpenedWindows.Track(new Microsoft.UI.Xaml.Window()).AppWindow.TitleBar;
        const double scale = 2D;
        const double spacing = 5D;
        var logo = new Microsoft.UI.Xaml.Controls.Border();

        ModernWindowChrome.PlaceLogo(null, titleBar, 1D);
        ModernWindowChrome.PlaceLogo(logo, null, 1D);
        var untouched = logo.Margin;
        ModernWindowChrome.PlaceLogo(logo, titleBar, scale);
        var placed = logo.Margin;
        ModernWindowChrome.PlaceLogo(logo, titleBar, scale);

        await Assert.That(untouched).IsEqualTo(default);
        await Assert.That(placed.Right).IsEqualTo((titleBar.RightInset / scale) + spacing);
        await Assert.That(logo.Margin).IsEqualTo(placed);
    }
}
