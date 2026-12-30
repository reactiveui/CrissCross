// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF.UI;
#endif
using FrameBorder = CrissCross.
#if REACTIVELIST_REACTIVE
    Reactive.
#endif
    WPF.UI.Controls.Border;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>ModernWindow</c>.</summary>
public sealed partial class ModernWindowPropertyTests
{
    /// <summary>Verifies BrowseBack keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BrowseBack_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow(),
            ModernWindow.BrowseBackProperty,
            UiValues.Command,
            static (owner, value) => owner.BrowseBack = value,
            static owner => owner.BrowseBack)).IsTrue();

    /// <summary>Verifies AppBarEnabled keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AppBarEnabled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow(),
            ModernWindow.AppBarEnabledProperty,
            UiValues.Flag,
            static (owner, value) => owner.AppBarEnabled = value,
            static owner => owner.AppBarEnabled)).IsTrue();

    /// <summary>Verifies AppBarLeft keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AppBarLeft_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow(),
            ModernWindow.AppBarLeftProperty,
            ObjectValues.ElementLists,
            static (owner, value) => owner.AppBarLeft = value,
            static owner => owner.AppBarLeft)).IsTrue();

    /// <summary>Verifies AppBarRight keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AppBarRight_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow(),
            ModernWindow.AppBarRightProperty,
            ObjectValues.ElementLists,
            static (owner, value) => owner.AppBarRight = value,
            static owner => owner.AppBarRight)).IsTrue();

    /// <summary>Verifies BackgroundContent keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BackgroundContent_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow(),
            ModernWindow.BackgroundContentProperty,
            UiValues.Content,
            static (owner, value) => owner.BackgroundContent = value,
            static owner => owner.BackgroundContent)).IsTrue();

    /// <summary>Verifies ForegroundContent keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ForegroundContent_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow(),
            ModernWindow.ForegroundContentProperty,
            ObjectValues.ElementLists,
            static (owner, value) => owner.ForegroundContent = value,
            static owner => owner.ForegroundContent)).IsTrue();

    /// <summary>Verifies IsTitleVisible keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsTitleVisible_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow(),
            ModernWindow.IsTitleVisibleProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsTitleVisible = value,
            static owner => owner.IsTitleVisible)).IsTrue();

    /// <summary>Verifies Logo keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Logo_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow(),
            ModernWindow.LogoProperty,
            ObjectValues.Pictures,
            static (owner, value) => owner.Logo = value,
            static owner => owner.Logo)).IsTrue();

    /// <summary>Verifies LogoData keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LogoData_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow(),
            ModernWindow.LogoDataProperty,
            ObjectValues.Shapes,
            static (owner, value) => owner.LogoData = value,
            static owner => owner.LogoData)).IsTrue();

    /// <summary>Verifies MainMenuVisible keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MainMenuVisible_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow(),
            ModernWindow.MainMenuVisibleProperty,
            Gen.Enum<Visibility>(),
            static (owner, value) => owner.MainMenuVisible = value,
            static owner => owner.MainMenuVisible)).IsTrue();

    /// <summary>Verifies MainTitle keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MainTitle_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow(),
            ModernWindow.MainTitleProperty,
            UiValues.Text,
            static (owner, value) => owner.MainTitle = value,
            static owner => owner.MainTitle)).IsTrue();

    /// <summary>Verifies MainTitleFont keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MainTitleFont_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow(),
            ModernWindow.MainTitleFontProperty,
            UiValues.Family,
            static (owner, value) => owner.MainTitleFont = value,
            static owner => owner.MainTitleFont)).IsTrue();

    /// <summary>Verifies MainMenu keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MainMenu_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow(),
            ModernWindow.MainMenuProperty,
            ObjectValues.ElementLists,
            static (owner, value) => owner.MainMenu = value,
            static owner => owner.MainMenu)).IsTrue();

    /// <summary>Verifies NavBar keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavBar_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow(),
            ModernWindow.NavBarProperty,
            ObjectValues.ElementLists,
            static (owner, value) => owner.NavBar = value,
            static owner => owner.NavBar)).IsTrue();

    /// <summary>Verifies NavBarBackButtonVisible keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavBarBackButtonVisible_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow(),
            ModernWindow.NavBarBackButtonVisibleProperty,
            Gen.Enum<Visibility>(),
            static (owner, value) => owner.NavBarBackButtonVisible = value,
            static owner => owner.NavBarBackButtonVisible)).IsTrue();

    /// <summary>Verifies NavBarLeft keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavBarLeft_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow(),
            ModernWindow.NavBarLeftProperty,
            ObjectValues.ElementLists,
            static (owner, value) => owner.NavBarLeft = value,
            static owner => owner.NavBarLeft)).IsTrue();

    /// <summary>Verifies NavBarLogoVisible keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavBarLogoVisible_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow(),
            ModernWindow.NavBarLogoVisibleProperty,
            Gen.Enum<Visibility>(),
            static (owner, value) => owner.NavBarLogoVisible = value,
            static owner => owner.NavBarLogoVisible)).IsTrue();

    /// <summary>Verifies NavBarVisible keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavBarVisible_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow(),
            ModernWindow.NavBarVisibleProperty,
            Gen.Enum<Visibility>(),
            static (owner, value) => owner.NavBarVisible = value,
            static owner => owner.NavBarVisible)).IsTrue();

    /// <summary>Verifies StatusBar keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StatusBar_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow(),
            ModernWindow.StatusBarProperty,
            ObjectValues.ElementLists,
            static (owner, value) => owner.StatusBar = value,
            static owner => owner.StatusBar)).IsTrue();

    /// <summary>Verifies TitleLogo keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TitleLogo_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow(),
            ModernWindow.TitleLogoProperty,
            ObjectValues.OptionalPictures,
            static (owner, value) => owner.TitleLogo = value,
            static owner => owner.TitleLogo)).IsTrue();

    /// <summary>Verifies TitleLogoData keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TitleLogoData_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow(),
            ModernWindow.TitleLogoDataProperty,
            ObjectValues.OptionalShapes,
            static (owner, value) => owner.TitleLogoData = value,
            static owner => owner.TitleLogoData)).IsTrue();

    /// <summary>Verifies TitleMargin keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TitleMargin_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow(),
            ModernWindow.TitleMarginProperty,
            UiValues.Margin,
            static (owner, value) => owner.TitleMargin = value,
            static owner => owner.TitleMargin)).IsTrue();

    /// <summary>A window template with a frame and no background animation is accepted.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_AcceptsAFrameWithoutAnAnimation()
    {
        var border = new FrameworkElementFactory(typeof(FrameBorder), "WindowBorder");
        using var modern = new ModernWindow { Template = new(typeof(ModernWindow)) { VisualTree = border } };
        var applied = modern.ApplyTemplate();
        modern.Close();
        await Assert.That(applied).IsTrue();
    }
}
