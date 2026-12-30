// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using ReactiveUI.Reactive;
using Subject = CrissCross.Reactive.WinUI.UI.ModernWindow<CrissCross.Reactive.WinUI.UI.Tests.GenericWindowModel>;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ReactiveUI;
using Subject = CrissCross.WinUI.UI.ModernWindow<CrissCross.WinUI.UI.Tests.GenericWindowModel>;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what the generic <c>ModernWindow</c> passes on to its content and its frame.</summary>
public sealed partial class ModernWindowPropertyTests
{
    /// <summary>The text and flags set on the window reach the chrome, and read back from the window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GenericWindow_TextAndFlags_ReachTheChrome()
    {
        var failure = string.Empty;
        _ = await UiProperty.Sample(
            static () => new Subject(),
            Gen.Select(Gen.String[Gen.Char.AlphaNumeric, 0, 8], Gen.Bool, Gen.Enum<Visibility>(), Drawn.Of),
            (window, input) =>
            {
                var (text, on, visibility) = input;
                window.Title = text;
                window.MainTitle = text;
                window.AppBarEnabled = on;
                window.IsTitleVisible = on;
                window.MainMenuVisible = visibility;
                window.NavBarBackButtonVisible = visibility;
                window.NavBarLogoVisible = visibility;
                window.NavBarVisible = visibility;
                var margin = new Thickness(text.Length);
                window.TitleMargin = margin;
                bool[] holds =
                [
                    window.Title == text && window.Chrome.Title == text,
                    window.MainTitle == text && window.Chrome.MainTitle == text,
                    window.AppBarEnabled == on && window.Chrome.AppBarEnabled == on && window.AppBarIsSticky == window.Chrome.AppBarIsSticky,
                    window.IsTitleVisible == on && window.Chrome.IsTitleVisible == on,
                    window.MainMenuVisible == visibility && window.Chrome.MainMenuVisible == visibility,
                    window.NavBarBackButtonVisible == visibility && window.Chrome.NavBarBackButtonVisible == visibility,
                    window.NavBarLogoVisible == visibility && window.Chrome.NavBarLogoVisible == visibility,
                    window.NavBarVisible == visibility && window.Chrome.NavBarVisible == visibility,
                    window.TitleMargin == margin && window.Chrome.TitleMargin == margin,
                ];
                if (Array.IndexOf(holds, false) is var broken and >= 0)
                {
                    failure = $"'{text}' {on} {visibility}: rule {broken}";
                }

                return true;
            });

        await Assert.That(failure).IsEqualTo(string.Empty);
    }

    /// <summary>The pictures, content, commands and lists of the window are those of the chrome.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GenericWindow_ObjectsAndLists_AreThoseOfTheChrome()
    {
        var failure = string.Empty;
        _ = await UiProperty.Sample(
            static () => new Subject(),
            Gen.Bool,
            (window, set) =>
            {
                var picture = set ? new Microsoft.UI.Xaml.Media.Imaging.BitmapImage() : null;
                var shape = set ? new RectangleGeometry() : null;
                var font = new FontFamily(set ? "Arial" : "Consolas");
                var command = set ? ReactiveCommand.Create(static () => { }) : null;
                object? content = set ? "content" : null;
                window.Logo = picture;
                window.TitleLogo = picture;
                window.LogoData = shape;
                window.TitleLogoData = shape;
                window.MainTitleFont = font;
                window.BrowseBack = command;
                window.BackgroundContent = content;
                bool[] holds =
                [
                    ReferenceEquals(window.Logo, window.Chrome.Logo) && ReferenceEquals(window.TitleLogo, window.Chrome.TitleLogo),
                    ReferenceEquals(window.LogoData, shape) && ReferenceEquals(window.TitleLogoData, shape),
                    window.MainTitleFont.Source == font.Source,
                    ReferenceEquals(window.BrowseBack, command),
                    Equals(window.BackgroundContent, content),
                    ReferenceEquals(window.AppBarLeft, window.Chrome.AppBarLeft) && ReferenceEquals(window.AppBarRight, window.Chrome.AppBarRight),
                    ReferenceEquals(window.ForegroundContent, window.Chrome.ForegroundContent) && ReferenceEquals(window.MainMenu, window.Chrome.MainMenu),
                    ReferenceEquals(window.NavBar, window.Chrome.NavBar) && ReferenceEquals(window.NavBarLeft, window.Chrome.NavBarLeft),
                    ReferenceEquals(window.StatusBar, window.Chrome.StatusBar),
                ];
                if (Array.IndexOf(holds, false) is var broken and >= 0)
                {
                    failure = $"{set}: rule {broken}";
                }

                return true;
            });

        await Assert.That(failure).IsEqualTo(string.Empty);
    }

    /// <summary>The size, names, view model and navigation settings are kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GenericWindow_SizeAndNamesAndViewModel_AreKept()
    {
        var failure = string.Empty;
        _ = await UiProperty.Sample(
            static () => new Subject(),
            Gen.Select(Gen.Int[SmallestSide, LargestSide], Gen.String[Gen.Char.AlphaNumeric, 1, 8], Gen.Bool, Drawn.Of),
            (window, input) =>
            {
                var (side, name, on) = input;
                window.Width = side;
                window.Height = side;
                window.MinWidth = SmallestSide;
                window.MinHeight = SmallestSide;
                window.Name = name;
                window.HostName = name;
                window.NavigateBackIsEnabled = on;
                var model = new GenericWindowModel();
                IViewFor view = window;
                view.ViewModel = model;
                bool[] holds =
                [
                    IsSize(window.Width, side) && IsSize(window.Height, side),
                    IsSize(window.MinWidth, SmallestSide) && IsSize(window.MinHeight, SmallestSide),
                    window.Name == name && window.NavigationFrame.Name == name,
                    window.HostName == name && window.NavigationFrame.HostName == name,
                    window.NavigateBackIsEnabled == on,
                    ReferenceEquals(window.ViewModel, model) && ReferenceEquals(window.BindingRoot, model) && ReferenceEquals(view.ViewModel, model),
                    ReferenceEquals(window.Chrome.DataContext, model),
                    ((ICanShowMessages)window).Owner == name,
                    !window.IsDisposed && window.BusyCalls.Count == 0,
                    window.CanNavigateBack is not null,
                    ReferenceEquals(window.NavigationTransitions, window.NavigationFrame.NavigationTransitions),
                ];
                if (Array.IndexOf(holds, false) is var broken and >= 0)
                {
                    failure = $"{side} {name} {on}: rule {broken}";
                }

                return true;
            });

        await Assert.That(failure).IsEqualTo(string.Empty);
    }

    /// <summary>Every interface names the window by the route of its frame.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GenericWindow_Interfaces_ShareTheRouteName() =>
        await Assert.That(await UiProperty.Sample(
            static () => new GenericProbe(),
            Gen.String[Gen.Char.AlphaNumeric, 1, 8],
            static (window, name) =>
            {
                window.HostName = name;
                window.ThemeChanged(name);
                var route = ((ISetNavigation)window).Name;
                ICanActivate activation = window;
                return ((IUseNavigation)window).Name == route
                    && ((INavigationHostWindow)window).Name == route
                    && ((IUseHostedNavigation)window).Name == route
                    && activation.Activated is not null
                    && activation.Deactivated is not null
                    && window.Streams();
            })).IsTrue();

    /// <summary>Compares a size with the one that was set.</summary>
    /// <param name="actual">The size read back.</param>
    /// <param name="expected">The size set.</param>
    /// <returns>True when they are the same.</returns>
    private static bool IsSize(double actual, double expected) => Math.Abs(actual - expected) < 1D;

    /// <summary>Reaches the protected streams.</summary>
    private sealed class GenericProbe : Subject
    {
        /// <summary>Tells whether both busy streams exist.</summary>
        /// <returns>True when they do.</returns>
        internal bool Streams() => BusyStatusText is not null && BusyVisibility is not null;
    }
}
