// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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

/// <summary>Properties of the generic form of <c>FluentNavigationWindow</c>.</summary>
public sealed partial class FluentNavigationWindowPropertyTests
{
    /// <summary>The <c>NavigateBackIsEnabled</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_NavigateBackIsEnabled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow<GenericModel>(),
            FluentNavigationWindow<GenericModel>.NavigateBackIsEnabledProperty,
            UiValues.Flag.Select(static value => (bool?)value),
            static (owner, value) => owner.NavigateBackIsEnabled = value,
            static owner => owner.NavigateBackIsEnabled)).IsTrue();

    /// <summary>The <c>TitleIcon</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_TitleIcon_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow<GenericModel>(),
            FluentNavigationWindow<GenericModel>.TitleIconProperty,
            ObjectValues.Pictures,
            static (owner, value) => owner.TitleIcon = value,
            static owner => owner.TitleIcon!)).IsTrue();

    /// <summary>The <c>TitleContent</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_TitleContent_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow<GenericModel>(),
            FluentNavigationWindow<GenericModel>.TitleContentProperty,
            UiValues.Content,
            static (owner, value) => owner.TitleContent = value,
            static owner => owner.TitleContent!)).IsTrue();

    /// <summary>The <c>TopContent</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_TopContent_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow<GenericModel>(),
            FluentNavigationWindow<GenericModel>.TopContentProperty,
            UiValues.Content,
            static (owner, value) => owner.TopContent = value,
            static owner => owner.TopContent!)).IsTrue();

    /// <summary>The <c>BottomContent</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_BottomContent_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow<GenericModel>(),
            FluentNavigationWindow<GenericModel>.BottomContentProperty,
            UiValues.Content,
            static (owner, value) => owner.BottomContent = value,
            static owner => owner.BottomContent!)).IsTrue();

    /// <summary>The <c>LeftContent</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_LeftContent_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow<GenericModel>(),
            FluentNavigationWindow<GenericModel>.LeftContentProperty,
            UiValues.Content,
            static (owner, value) => owner.LeftContent = value,
            static owner => owner.LeftContent!)).IsTrue();

    /// <summary>The <c>RightContent</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_RightContent_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow<GenericModel>(),
            FluentNavigationWindow<GenericModel>.RightContentProperty,
            UiValues.Content,
            static (owner, value) => owner.RightContent = value,
            static owner => owner.RightContent!)).IsTrue();

    /// <summary>The <c>TitleHeader</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_TitleHeader_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow<GenericModel>(),
            FluentNavigationWindow<GenericModel>.TitleHeaderProperty,
            UiValues.Content,
            static (owner, value) => owner.TitleHeader = value,
            static owner => owner.TitleHeader!)).IsTrue();

    /// <summary>The <c>ShowMaximize</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_ShowMaximize_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow<GenericModel>(),
            FluentNavigationWindow<GenericModel>.ShowMaximizeProperty,
            UiValues.Flag,
            static (owner, value) => owner.ShowMaximize = value,
            static owner => owner.ShowMaximize)).IsTrue();

    /// <summary>The <c>ShowMinimize</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_ShowMinimize_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow<GenericModel>(),
            FluentNavigationWindow<GenericModel>.ShowMinimizeProperty,
            UiValues.Flag,
            static (owner, value) => owner.ShowMinimize = value,
            static owner => owner.ShowMinimize)).IsTrue();

    /// <summary>The <c>ShowHelp</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_ShowHelp_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow<GenericModel>(),
            FluentNavigationWindow<GenericModel>.ShowHelpProperty,
            UiValues.Flag,
            static (owner, value) => owner.ShowHelp = value,
            static owner => owner.ShowHelp)).IsTrue();

    /// <summary>The <c>ShowClose</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_ShowClose_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow<GenericModel>(),
            FluentNavigationWindow<GenericModel>.ShowCloseProperty,
            UiValues.Flag,
            static (owner, value) => owner.ShowClose = value,
            static owner => owner.ShowClose)).IsTrue();

    /// <summary>The <c>Transition</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_Transition_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow<GenericModel>(),
            FluentNavigationWindow<GenericModel>.TransitionProperty,
            Gen.Enum<TransitionType>(),
            static (owner, value) => owner.Transition = value,
            static owner => owner.Transition)).IsTrue();

    /// <summary>The <c>WindowCornerPreference</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_WindowCornerPreference_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow<GenericModel>(),
            FluentNavigationWindow<GenericModel>.WindowCornerPreferenceProperty,
            Gen.Enum<WindowCornerPreference>(),
            static (owner, value) => owner.WindowCornerPreference = value,
            static owner => owner.WindowCornerPreference)).IsTrue();

    /// <summary>The <c>WindowBackdropType</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_WindowBackdropType_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow<GenericModel>(),
            FluentNavigationWindow<GenericModel>.WindowBackdropTypeProperty,
            Gen.Enum<WindowBackdropType>(),
            static (owner, value) => owner.WindowBackdropType = value,
            static owner => owner.WindowBackdropType)).IsTrue();

    /// <summary>The <c>ExtendsContentIntoTitleBar</c> member of the generic form keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Generic_ExtendsContentIntoTitleBar_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow<GenericModel>(),
            FluentNavigationWindow<GenericModel>.ExtendsContentIntoTitleBarProperty,
            UiValues.Flag,
            static (owner, value) => owner.ExtendsContentIntoTitleBar = value,
            static owner => owner.ExtendsContentIntoTitleBar)).IsTrue();

    /// <summary>The view model of the generic form.</summary>
    private sealed class GenericModel : RxObject;
}
