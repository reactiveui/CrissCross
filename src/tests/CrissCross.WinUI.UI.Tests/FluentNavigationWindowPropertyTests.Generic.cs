// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using ReactiveUI;
using Subject = CrissCross.Reactive.WinUI.UI.Controls.FluentNavigationWindow<CrissCross.Reactive.WinUI.UI.Tests.GenericWindowModel>;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using ReactiveUI;
using Subject = CrissCross.WinUI.UI.Controls.FluentNavigationWindow<CrissCross.WinUI.UI.Tests.GenericWindowModel>;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what the generic <c>FluentNavigationWindow</c> keeps and passes on.</summary>
public sealed partial class FluentNavigationWindowPropertyTests
{
    /// <summary>The content, flags and texts set on the window read back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GenericWindow_ContentAndFlags_AreKept()
    {
        var failure = string.Empty;
        _ = await UiProperty.Sample(
            static () => new Subject(),
            Gen.Select(Gen.String[Gen.Char.AlphaNumeric, 1, 8], Gen.Bool, Drawn.Of),
            (window, input) =>
            {
                var (text, on) = input;
                window.TitleContent = text;
                window.TitleHeader = text;
                window.TopContent = text;
                window.LeftContent = text;
                window.RightContent = text;
                window.BottomContent = text;
                window.ShowMaximize = on;
                window.ShowMinimize = on;
                window.ShowHelp = on;
                window.ShowClose = on;
                window.Title = text;
                window.Name = text;
                window.NavigateBackIsEnabled = on;
                bool[] holds =
                [
                    Equals(window.TitleContent, text) && Equals(window.TitleHeader, text),
                    Equals(window.TopContent, text) && Equals(window.BottomContent, text),
                    Equals(window.LeftContent, text) && Equals(window.RightContent, text),
                    window.ShowMaximize == on && window.ShowMinimize == on,
                    window.ShowHelp == on && window.ShowClose == on,
                    window.Title == text,
                    window.Name == text && ((ICanShowMessages)window).Owner == text,
                    window.NavigateBackIsEnabled == on,
                    window.CanNavigateBack is not null,
                    ReferenceEquals(window.NavigationTransitions, window.NavigationFrame.NavigationTransitions),
                    window.Chrome is not null,
                ];
                if (Array.IndexOf(holds, false) is var broken and >= 0)
                {
                    failure = $"'{text}' {on}: rule {broken}";
                }

                return true;
            });

        await Assert.That(failure).IsEqualTo(string.Empty);
    }

    /// <summary>The pictures, brushes, content and view model set on the window read back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GenericWindow_ObjectsAndViewModel_AreKept()
    {
        var failure = string.Empty;
        _ = await UiProperty.Sample(
            static () => new Subject(),
            Gen.Bool,
            (window, set) =>
            {
                var icon = set ? new Microsoft.UI.Xaml.Media.Imaging.BitmapImage() : null;
                var brush = set ? new SolidColorBrush() : null;
                var content = set ? new Microsoft.UI.Xaml.Controls.Grid() : null;
                var model = new GenericWindowModel();
                IViewFor view = window;
                window.TitleIcon = icon;
                window.Background = brush;
                window.Content = content;
                view.ViewModel = model;
                bool[] holds =
                [
                    ReferenceEquals(window.TitleIcon, icon),
                    ReferenceEquals(window.Background, brush),
                    ReferenceEquals(window.Content, content),
                    ReferenceEquals(window.ViewModel, model) && ReferenceEquals(window.BindingRoot, model) && ReferenceEquals(view.ViewModel, model),
                    ((ICanActivate)window).Activated is not null && ((ICanActivate)window).Deactivated is not null,
                ];
                if (Array.IndexOf(holds, false) is var broken and >= 0)
                {
                    failure = $"{set}: rule {broken}";
                }

                return true;
            });

        await Assert.That(failure).IsEqualTo(string.Empty);
    }

    /// <summary>The size, the corner and the backdrop set on the window read back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GenericWindow_SizeAndAppearance_AreKept()
    {
        var failure = string.Empty;
        _ = await UiProperty.Sample(
            static () => new Subject(),
            Gen.Select(Gen.Int[500, 800], Gen.Enum<WindowCornerPreference>(), Gen.Enum<WindowBackdropType>(), Gen.Bool, Drawn.Of),
            (window, input) =>
            {
                var (side, corner, backdrop, extends) = input;
                window.MinWidth = side;
                window.MinHeight = side;
                window.Width = side;
                window.Height = side;
                window.WindowCornerPreference = corner;
                window.WindowBackdropType = backdrop;
                window.ExtendsContentIntoTitleBar = extends;
                bool[] holds =
                [
                    Math.Abs(window.Width - side) < 1D && Math.Abs(window.Height - side) < 1D,
                    Math.Abs(window.MinWidth - side) < 1D && Math.Abs(window.MinHeight - side) < 1D,
                    window.WindowCornerPreference == corner,
                    window.WindowBackdropType == backdrop,
                    window.ExtendsContentIntoTitleBar == extends,
                ];
                if (Array.IndexOf(holds, false) is var broken and >= 0)
                {
                    failure = $"{side} {corner} {backdrop} {extends}: rule {broken}";
                }

                return true;
            });

        await Assert.That(failure).IsEqualTo(string.Empty);
    }
}
