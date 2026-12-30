// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
using ReactiveUI.Reactive;
#else
using CrissCross.WPF.UI.Controls;
using ReactiveUI;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>FluentNavigationWindow</c>.</summary>
public sealed partial class FluentNavigationWindowPropertyTests
{
    /// <summary>Verifies NavigateBackIsEnabled keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateBackIsEnabled_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow(),
            FluentNavigationWindow.NavigateBackIsEnabledProperty,
            UiValues.Flag.Nullable(),
            static (owner, value) => owner.NavigateBackIsEnabled = value,
            static owner => owner.NavigateBackIsEnabled)).IsTrue();

    /// <summary>Verifies TitleIcon keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TitleIcon_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow(),
            FluentNavigationWindow.TitleIconProperty,
            ObjectValues.OptionalPictures,
            static (owner, value) => owner.TitleIcon = value,
            static owner => owner.TitleIcon)).IsTrue();

    /// <summary>Verifies TitleContent keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TitleContent_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow(),
            FluentNavigationWindow.TitleContentProperty,
            UiValues.Content,
            static (owner, value) => owner.TitleContent = value,
            static owner => owner.TitleContent!)).IsTrue();

    /// <summary>Verifies TopContent keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TopContent_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow(),
            FluentNavigationWindow.TopContentProperty,
            UiValues.Content,
            static (owner, value) => owner.TopContent = value,
            static owner => owner.TopContent!)).IsTrue();

    /// <summary>Verifies BottomContent keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BottomContent_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow(),
            FluentNavigationWindow.BottomContentProperty,
            UiValues.Content,
            static (owner, value) => owner.BottomContent = value,
            static owner => owner.BottomContent!)).IsTrue();

    /// <summary>Verifies LeftContent keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LeftContent_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow(),
            FluentNavigationWindow.LeftContentProperty,
            UiValues.Content,
            static (owner, value) => owner.LeftContent = value,
            static owner => owner.LeftContent!)).IsTrue();

    /// <summary>Verifies RightContent keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RightContent_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow(),
            FluentNavigationWindow.RightContentProperty,
            UiValues.Content,
            static (owner, value) => owner.RightContent = value,
            static owner => owner.RightContent!)).IsTrue();

    /// <summary>Verifies TitleHeader keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TitleHeader_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow(),
            FluentNavigationWindow.TitleHeaderProperty,
            UiValues.Content,
            static (owner, value) => owner.TitleHeader = value,
            static owner => owner.TitleHeader!)).IsTrue();

    /// <summary>Verifies ShowMaximize keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowMaximize_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow(),
            FluentNavigationWindow.ShowMaximizeProperty,
            UiValues.Flag,
            static (owner, value) => owner.ShowMaximize = value,
            static owner => owner.ShowMaximize)).IsTrue();

    /// <summary>Verifies ShowMinimize keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowMinimize_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow(),
            FluentNavigationWindow.ShowMinimizeProperty,
            UiValues.Flag,
            static (owner, value) => owner.ShowMinimize = value,
            static owner => owner.ShowMinimize)).IsTrue();

    /// <summary>Verifies ShowHelp keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowHelp_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow(),
            FluentNavigationWindow.ShowHelpProperty,
            UiValues.Flag,
            static (owner, value) => owner.ShowHelp = value,
            static owner => owner.ShowHelp)).IsTrue();

    /// <summary>Verifies ShowClose keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowClose_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow(),
            FluentNavigationWindow.ShowCloseProperty,
            UiValues.Flag,
            static (owner, value) => owner.ShowClose = value,
            static owner => owner.ShowClose)).IsTrue();

    /// <summary>Verifies the window takes its frame from the template and names it after itself.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigationFrame_ComesFromTheTemplate()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var window = new FluentNavigationWindow { Name = "FluentFrameHost" };
            try
            {
                window.Show();
                return window.NavigationFrame is { } frame
                    && frame.HostName == window.Name
                    && ReferenceEquals(frame, window.GetValue(FluentNavigationWindow.NavigationFrameProperty));
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Verifies Transition keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Transition_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentNavigationWindow(),
            FluentNavigationWindow.TransitionProperty,
            Gen.Enum<TransitioningContentControl.TransitionType>(),
            static (owner, value) => owner.Transition = value,
            static owner => owner.Transition)).IsTrue();

    /// <summary>A window whose template has no parts, or that has no template, is accepted.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_AcceptsNoPartsAndNoTemplate()
    {
        var fluent = new FluentNavigationWindow { Template = new(typeof(FluentNavigationWindow)) };
        _ = fluent.ApplyTemplate();
        fluent.OnApplyTemplate();
        fluent.Template = null;
        fluent.OnApplyTemplate();
        fluent.Close();
        await Assert.That(fluent.Template is null).IsTrue();
    }
}
