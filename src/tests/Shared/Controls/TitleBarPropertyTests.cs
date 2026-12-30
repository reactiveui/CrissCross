// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using ApplicationTheme = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationTheme;
using Border = Microsoft.UI.Xaml.Controls.Border;
using TitleBar = CrissCross.Reactive.WinUI.UI.Controls.TitleBar;
using Window = CrissCross.Reactive.WinUI.UI.Controls.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using ApplicationTheme = CrissCross.WinUI.UI.Appearance.ApplicationTheme;
using Border = Microsoft.UI.Xaml.Controls.Border;
using TitleBar = CrissCross.WinUI.UI.Controls.TitleBar;
using Window = CrissCross.WinUI.UI.Controls.Window;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>TitleBar</c>.</summary>
public sealed partial class TitleBarPropertyTests
{
    /// <summary>Verifies ApplicationTheme keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplicationTheme_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TitleBar(),
            TitleBar.ApplicationThemeProperty,
            Gen.Enum<ApplicationTheme>(),
            static (owner, value) => owner.ApplicationTheme = value,
            static owner => owner.ApplicationTheme)).IsTrue();

    /// <summary>Verifies Title keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Title_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TitleBar(),
            TitleBar.TitleProperty,
            UiValues.Text,
            static (owner, value) => owner.Title = value,
            static owner => owner.Title)).IsTrue();

    /// <summary>Verifies Header keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Header_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TitleBar(),
            TitleBar.HeaderProperty,
            UiValues.Content,
            static (owner, value) => owner.Header = value,
            static owner => owner.Header)).IsTrue();

    /// <summary>Verifies TitleContent keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TitleContent_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TitleBar(),
            TitleBar.TitleContentProperty,
            UiValues.Content,
            static (owner, value) => owner.TitleContent = value,
            static owner => owner.TitleContent)).IsTrue();

    /// <summary>Verifies ButtonsForeground keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ButtonsForeground_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TitleBar(),
            TitleBar.ButtonsForegroundProperty,
            UiValues.Paint,
            static (owner, value) => owner.ButtonsForeground = value,
            static owner => owner.ButtonsForeground)).IsTrue();

    /// <summary>Verifies ButtonsBackground keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ButtonsBackground_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TitleBar(),
            TitleBar.ButtonsBackgroundProperty,
            UiValues.Paint,
            static (owner, value) => owner.ButtonsBackground = value,
            static owner => owner.ButtonsBackground)).IsTrue();

    /// <summary>Verifies ForceShutdown keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ForceShutdown_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TitleBar(),
            TitleBar.ForceShutdownProperty,
            UiValues.Flag,
            static (owner, value) => owner.ForceShutdown = value,
            static owner => owner.ForceShutdown)).IsTrue();

    /// <summary>Verifies ShowMaximize keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowMaximize_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TitleBar(),
            TitleBar.ShowMaximizeProperty,
            UiValues.Flag,
            static (owner, value) => owner.ShowMaximize = value,
            static owner => owner.ShowMaximize)).IsTrue();

    /// <summary>Verifies ShowMinimize keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowMinimize_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TitleBar(),
            TitleBar.ShowMinimizeProperty,
            UiValues.Flag,
            static (owner, value) => owner.ShowMinimize = value,
            static owner => owner.ShowMinimize)).IsTrue();

    /// <summary>Verifies ShowHelp keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowHelp_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TitleBar(),
            TitleBar.ShowHelpProperty,
            UiValues.Flag,
            static (owner, value) => owner.ShowHelp = value,
            static owner => owner.ShowHelp)).IsTrue();

    /// <summary>Verifies ShowClose keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowClose_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TitleBar(),
            TitleBar.ShowCloseProperty,
            UiValues.Flag,
            static (owner, value) => owner.ShowClose = value,
            static owner => owner.ShowClose)).IsTrue();

    /// <summary>Verifies CanMaximize keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CanMaximize_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TitleBar(),
            TitleBar.CanMaximizeProperty,
            UiValues.Flag,
            static (owner, value) => owner.CanMaximize = value,
            static owner => owner.CanMaximize)).IsTrue();

    /// <summary>Verifies Icon reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new TitleBar(),
            TitleBar.IconProperty,
            static owner => owner.Icon)).IsTrue();

    /// <summary>Verifies Content reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Content_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new TitleBar(),
            TitleBar.ContentProperty,
            static owner => owner.Content)).IsTrue();

    /// <summary>Verifies CloseWindowByDoubleClickOnIcon keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CloseWindowByDoubleClickOnIcon_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new TitleBar(),
            TitleBar.CloseWindowByDoubleClickOnIconProperty,
            UiValues.Flag,
            static (owner, value) => owner.CloseWindowByDoubleClickOnIcon = value,
            static owner => owner.CloseWindowByDoubleClickOnIcon)).IsTrue();
}
