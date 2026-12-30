// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;
#if REACTIVE_SHIM
using static ReactiveUI.Reactive.TransitioningContentControl;
#else
using static ReactiveUI.TransitioningContentControl;
#endif
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of the generic form of <c>ModernWindow</c>.</summary>
public sealed partial class ModernWindowPropertyTests
{
    /// <summary>The <c>AppBarEnabled</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_AppBarEnabled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow<GenericModel>(),
            ModernWindow<GenericModel>.AppBarEnabledProperty,
            UiValues.Flag,
            static (owner, value) => owner.AppBarEnabled = value,
            static owner => owner.AppBarEnabled)).IsTrue();

    /// <summary>The <c>BackgroundContent</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_BackgroundContent_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow<GenericModel>(),
            ModernWindow<GenericModel>.BackgroundContentProperty,
            UiValues.Content,
            static (owner, value) => owner.BackgroundContent = value,
            static owner => owner.BackgroundContent)).IsTrue();

    /// <summary>The <c>IsTitleVisible</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_IsTitleVisible_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow<GenericModel>(),
            ModernWindow<GenericModel>.IsTitleVisibleProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsTitleVisible = value,
            static owner => owner.IsTitleVisible)).IsTrue();

    /// <summary>The <c>Logo</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_Logo_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow<GenericModel>(),
            ModernWindow<GenericModel>.LogoProperty,
            ObjectValues.Pictures,
            static (owner, value) => owner.Logo = value,
            static owner => owner.Logo)).IsTrue();

    /// <summary>The <c>LogoData</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_LogoData_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow<GenericModel>(),
            ModernWindow<GenericModel>.LogoDataProperty,
            ObjectValues.Shapes,
            static (owner, value) => owner.LogoData = value,
            static owner => owner.LogoData)).IsTrue();

    /// <summary>The <c>MainMenuVisible</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_MainMenuVisible_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow<GenericModel>(),
            ModernWindow<GenericModel>.MainMenuVisibleProperty,
            Gen.Enum<Visibility>(),
            static (owner, value) => owner.MainMenuVisible = value,
            static owner => owner.MainMenuVisible)).IsTrue();

    /// <summary>The <c>MainTitle</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_MainTitle_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow<GenericModel>(),
            ModernWindow<GenericModel>.MainTitleProperty,
            UiValues.Text,
            static (owner, value) => owner.MainTitle = value,
            static owner => owner.MainTitle)).IsTrue();

    /// <summary>The <c>MainTitleFont</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_MainTitleFont_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow<GenericModel>(),
            ModernWindow<GenericModel>.MainTitleFontProperty,
            UiValues.Family,
            static (owner, value) => owner.MainTitleFont = value,
            static owner => owner.MainTitleFont)).IsTrue();

    /// <summary>The <c>NavBarBackButtonVisible</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_NavBarBackButtonVisible_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow<GenericModel>(),
            ModernWindow<GenericModel>.NavBarBackButtonVisibleProperty,
            Gen.Enum<Visibility>(),
            static (owner, value) => owner.NavBarBackButtonVisible = value,
            static owner => owner.NavBarBackButtonVisible)).IsTrue();

    /// <summary>The <c>NavBarLogoVisible</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_NavBarLogoVisible_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow<GenericModel>(),
            ModernWindow<GenericModel>.NavBarLogoVisibleProperty,
            Gen.Enum<Visibility>(),
            static (owner, value) => owner.NavBarLogoVisible = value,
            static owner => owner.NavBarLogoVisible)).IsTrue();

    /// <summary>The <c>NavBarVisible</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_NavBarVisible_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow<GenericModel>(),
            ModernWindow<GenericModel>.NavBarVisibleProperty,
            Gen.Enum<Visibility>(),
            static (owner, value) => owner.NavBarVisible = value,
            static owner => owner.NavBarVisible)).IsTrue();

    /// <summary>The <c>TitleLogo</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_TitleLogo_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow<GenericModel>(),
            ModernWindow<GenericModel>.TitleLogoProperty,
            ObjectValues.Pictures,
            static (owner, value) => owner.TitleLogo = value,
            static owner => owner.TitleLogo!)).IsTrue();

    /// <summary>The <c>TitleLogoData</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_TitleLogoData_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow<GenericModel>(),
            ModernWindow<GenericModel>.TitleLogoDataProperty,
            ObjectValues.Shapes,
            static (owner, value) => owner.TitleLogoData = value,
            static owner => owner.TitleLogoData!)).IsTrue();

    /// <summary>The <c>TitleMargin</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_TitleMargin_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow<GenericModel>(),
            ModernWindow<GenericModel>.TitleMarginProperty,
            UiValues.Margin,
            static (owner, value) => owner.TitleMargin = value,
            static owner => owner.TitleMargin)).IsTrue();

    /// <summary>The <c>NavigateBackIsEnabled</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_NavigateBackIsEnabled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow<GenericModel>(),
            ModernWindow<GenericModel>.NavigateBackIsEnabledProperty,
            UiValues.Flag.Select(static value => (bool?)value),
            static (owner, value) => owner.NavigateBackIsEnabled = value,
            static owner => owner.NavigateBackIsEnabled)).IsTrue();

    /// <summary>The <c>Transition</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_Transition_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ModernWindow<GenericModel>(),
            ModernWindow<GenericModel>.TransitionProperty,
            Gen.Enum<TransitionType>(),
            static (owner, value) => owner.Transition = value,
            static owner => owner.Transition)).IsTrue();

    /// <summary>The view model of the generic form.</summary>
    private sealed class GenericModel : RxObject;
}
