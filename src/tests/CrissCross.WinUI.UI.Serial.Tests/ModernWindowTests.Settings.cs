// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
#if REACTIVE_SHIM
using CrissCross.Reactive;
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings, the busy work and the disposal of <see cref="ModernWindow"/>.</summary>
public sealed partial class ModernWindowTests
{
    /// <summary>A size that differs from the default of a window.</summary>
    private const double Size = 800D;

    /// <summary>A smallest size that differs from the default of a window.</summary>
    private const double Smallest = 400D;

    /// <summary>A title.</summary>
    private const string Heading = "Heading";

    /// <summary>The margin around the title.</summary>
    private const double Margin = 3D;

    /// <summary>Every setting of the window reaches its chrome or its frame, and reads back.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Settings_ReadBack()
    {
        var window = new Probe();
        window.Activate();
        List<string> wrong = [];
        try
        {
            var name = $"modern-{Guid.NewGuid():n}";
            CheckFrame(wrong, window, name);
            CheckChrome(wrong, window);
            CheckBusy(wrong, window, name);
        }
        finally
        {
            window.StopListening();
            window.StopAppBarListeners();
            window.Close();
            window.Dispose();
            window.Dispose();
            Check(wrong, "Disposed", window.IsDisposed);
        }

        var failed = string.Join(",", wrong);

        await Assert.That(failed).IsEqualTo(string.Empty);
    }

    /// <summary>Checks the settings of the frame of the window.</summary>
    /// <param name="wrong">The failed settings.</param>
    /// <param name="window">The window.</param>
    /// <param name="name">The name for the window.</param>
    private static void CheckFrame(List<string> wrong, Probe window, string name)
    {
        window.Name = name;
        window.Title = Heading;
        window.Width = Size;
        window.Height = Size;
        window.MinWidth = Smallest;
        window.MinHeight = Smallest;

        Check(wrong, "Name", window.Name == name && ((ICanShowMessages)window).Owner == name);
        Check(wrong, "Title", window.Title == Heading && window.Chrome.Title == Heading);
        window.Title = null!;
        Check(wrong, "NoTitle", window.Chrome.Title.Length == 0);
        Check(wrong, "Width", window.Width > 0D && window.Height > 0D);
        Check(wrong, "Minimum", DoubleComparison.AreClose(window.MinWidth, Smallest) && DoubleComparison.AreClose(window.MinHeight, Smallest));
    }

    /// <summary>Checks the settings of the chrome of the window.</summary>
    /// <param name="wrong">The failed settings.</param>
    /// <param name="window">The window.</param>
    private static void CheckChrome(List<string> wrong, Probe window)
    {
        var font = new FontFamily("Segoe UI");
        var geometry = new RectangleGeometry();
        var image = new BitmapImage();
        var content = new object();
        Thickness margin = new(Margin);
        window.AppBarEnabled = true;
        window.BackgroundContent = content;
        window.IsTitleVisible = false;
        window.Logo = image;
        window.LogoData = geometry;
        window.MainMenuVisible = Visibility.Collapsed;
        window.MainTitle = Heading;
        window.MainTitleFont = font;
        window.NavBarBackButtonVisible = Visibility.Collapsed;
        window.NavBarLogoVisible = Visibility.Collapsed;
        window.NavBarVisible = Visibility.Collapsed;
        window.TitleLogo = image;
        window.TitleLogoData = geometry;
        window.TitleMargin = margin;

        Check(wrong, "AppBar", window.AppBarEnabled && !window.AppBarIsSticky);
        Check(wrong, "Background", ReferenceEquals(window.BackgroundContent, content));
        Check(wrong, "Logo", !window.IsTitleVisible && ReferenceEquals(window.Logo, image) && ReferenceEquals(window.LogoData, geometry));
        Check(wrong, "Menu", window.MainMenuVisible == Visibility.Collapsed && window.MainTitle == Heading && ReferenceEquals(window.MainTitleFont, font));
        Check(wrong, "BackButton", window.NavBarBackButtonVisible == Visibility.Collapsed && window.NavBarLogoVisible == Visibility.Collapsed);
        Check(wrong, "NavBar", window.NavBarVisible == Visibility.Collapsed);
        Check(wrong, "TitleLogo", ReferenceEquals(window.TitleLogo, image) && ReferenceEquals(window.TitleLogoData, geometry) && window.TitleMargin == margin);
        var items = window.AppBarLeft.Count + window.AppBarRight.Count + window.ForegroundContent.Count + window.MainMenu.Count;
        Check(wrong, "Lists", items + window.NavBar.Count + window.NavBarLeft.Count + window.StatusBar.Count == 0);
        Check(wrong, "BrowseBack", window.BrowseBack is { } back && !back.CanExecute(null));
        window.BrowseBack!.Execute(null);
        window.ThemeChanged("Dark");
    }

    /// <summary>Checks busy work reaches the streams of the window.</summary>
    /// <param name="wrong">The failed settings.</param>
    /// <param name="window">The window.</param>
    /// <param name="name">The name of the window.</param>
    private static void CheckBusy(List<string> wrong, Probe window, string name)
    {
        List<string> heard = [];
        using var text = window.Status.Subscribe(heard.Add);
        using var shown = window.Shown.Subscribe(visibility => heard.Add($"{visibility}"));
        var requester = new TestMessageWindow(name);
        requester.IsBusy("load", true, "loading");
        requester.IsBusy("load", false);
        Check(wrong, "Busy", window.BusyCalls.Count == 0 && heard.Contains("loading") && heard.Contains("Visible"));
    }

    /// <summary>Records a setting that did not read back.</summary>
    /// <param name="wrong">The failed settings.</param>
    /// <param name="setting">The setting.</param>
    /// <param name="holds">Whether it read back.</param>
    private static void Check(List<string> wrong, string setting, bool holds)
    {
        if (holds)
        {
            return;
        }

        wrong.Add(setting);
    }

    /// <summary>Reaches the busy streams of the window.</summary>
    private sealed class Probe : ModernWindow
    {
        /// <summary>Gets the busy text.</summary>
        internal IObservable<string> Status => BusyStatusText;

        /// <summary>Gets the visibility of the busy display.</summary>
        internal IObservable<Visibility> Shown => BusyVisibility;
    }
}
