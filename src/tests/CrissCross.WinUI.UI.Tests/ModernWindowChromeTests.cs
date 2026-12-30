// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Windows.System;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using LibraryWindow = CrissCross.Reactive.WinUI.UI.Controls.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using LibraryWindow = CrissCross.WinUI.UI.Controls.Window;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how clicks open and close the app bar of a <see cref="ModernWindowChrome"/>.</summary>
public sealed partial class ModernWindowChromeTests
{
    /// <summary>An element of 100 by 50 includes its edges.</summary>
    /// <param name="x">The horizontal position.</param>
    /// <param name="y">The vertical position.</param>
    /// <param name="expected">Whether the point is inside.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0D, 0D, true)]
    [Arguments(100D, 50D, true)]
    [Arguments(40D, 20D, true)]
    [Arguments(-1D, 20D, false)]
    [Arguments(40D, -1D, false)]
    [Arguments(101D, 20D, false)]
    [Arguments(40D, 51D, false)]
    public async Task IsInside_IncludesTheEdges(double x, double y, bool expected)
    {
        const double width = 100D;
        const double height = 50D;

        await Assert.That(ModernWindowChrome.IsInside(new(x, y), width, height)).IsEqualTo(expected);
    }

    /// <summary>A right click opens a closed app bar. A left click closes an open one, unless it is sticky.</summary>
    /// <param name="isOpen">Whether the app bar is open.</param>
    /// <param name="isSticky">Whether the app bar stays open.</param>
    /// <param name="isRightClick">Whether the right button is pressed.</param>
    /// <param name="expected">The new state, or null when nothing changes.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false, false, true, true)]
    [Arguments(false, true, true, true)]
    [Arguments(true, false, true, null)]
    [Arguments(true, false, false, false)]
    [Arguments(true, true, false, null)]
    [Arguments(false, false, false, null)]
    public async Task GetClickAction_DependsOnTheButton(bool isOpen, bool isSticky, bool isRightClick, bool? expected) =>
        await Assert.That(ModernWindowChrome.GetClickAction(isOpen, isSticky, isRightClick)).IsEqualTo(expected);

    /// <summary>Clicks outside the bar and Windows with Z open and close the app bar, unless it is sticky or off.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ClicksAndKeys_OpenAndCloseTheAppBar()
    {
        var chrome = new ModernWindowChrome();
        List<string> states = [];
        void Note() => states.Add($"{chrome.AppBarIsSticky}");
        Func<UIElement, Windows.Foundation.Point> outside = static _ => new(-1D, -1D);
        ModernWindowChrome.HandleKey(chrome, VirtualKey.A, true);
        ModernWindowChrome.HandleKey(chrome, VirtualKey.Z, false);
        ModernWindowChrome.HandlePress(chrome, outside, false);
        ModernWindowChrome.HandlePress(chrome, outside, true);
        Note();
        ModernWindowChrome.HandlePress(chrome, outside, false);
        ModernWindowChrome.HandleKey(chrome, VirtualKey.Z, true);
        ModernWindowChrome.HandleKey(chrome, VirtualKey.Z, true);
        chrome.ShowAppBar(true);
        Note();
        ModernWindowChrome.HandleKey(chrome, VirtualKey.Z, true);
        chrome.AppBarEnabled = true;
        chrome.AppBarEnabled = false;
        chrome.ShowAppBar(true);
        Note();
        var seen = string.Join(" ", states);

        await Assert.That(seen).IsEqualTo("False True True");
    }

    /// <summary>A chrome whose window closed as soon as it opened can change its theme without an error.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ThemeChange_AfterTheWindowClosedAtOnce_IsHarmless()
    {
        var chrome = new ModernWindowChrome();
        var window = OpenedWindows.Track(new LibraryWindow { Content = chrome, Name = $"closed-{Guid.NewGuid():n}" });
        window.Activate();
        window.Close();
        _ = await TestWindow.WaitUntil(() => chrome.IsLoaded);

        chrome.RequestedTheme = ElementTheme.Light;
        chrome.RequestedTheme = ElementTheme.Dark;
        await Task.Yield();

        await Assert.That(chrome.RequestedTheme).IsEqualTo(ElementTheme.Dark);
    }

    /// <summary>In a window of the library the chrome takes over the title bar and follows the theme, logo and activation.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task InALibraryWindow_TheChromeFollowsTheWindow()
    {
        var seen = string.Empty;
        const double side = 8D;
        var chrome = new ModernWindowChrome { LogoData = new Microsoft.UI.Xaml.Media.RectangleGeometry { Rect = new(0D, 0D, side, side) }, NavigationFrame = null };
        var root = new Microsoft.UI.Xaml.Controls.Grid();
        chrome.ShowAppBar(true);
        root.Children.Add(chrome);
        var window = OpenedWindows.Track(new LibraryWindow { Content = root, Name = $"chrome-{Guid.NewGuid():n}" });
        window.Activate();
        try
        {
            _ = await TestWindow.WaitUntil(() => chrome.IsLoaded);
            chrome.UpdateLayout();
            var extends = window.ExtendsContentIntoTitleBar;
            chrome.RequestedTheme = ElementTheme.Light;
            var light = window.AppWindow.TitleBar.ButtonForegroundColor == Microsoft.UI.Colors.Black;
            chrome.RequestedTheme = ElementTheme.Dark;
            var dark = await TestWindow.WaitUntil(() => window.AppWindow.TitleBar.ButtonForegroundColor == Microsoft.UI.Colors.White);
            chrome.SetActive(false);
            chrome.IsTitleVisible = true;
            chrome.UpdateLayout();
            _ = root.Children.Remove(chrome);
            _ = await TestWindow.WaitUntil(() => !chrome.IsLoaded);
            chrome.RequestedTheme = ElementTheme.Light;
            seen = $"{extends} {light} {dark} {chrome.NavigationFrame is null}";
        }
        finally
        {
            window.Close();
        }

        await Assert.That(seen).IsEqualTo("True True True True");
    }
}
