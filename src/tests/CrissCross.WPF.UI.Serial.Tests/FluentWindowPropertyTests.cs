// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Interop;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>FluentWindow</c>.</summary>
public sealed class FluentWindowPropertyTests
{
    /// <summary>A backdrop Windows does not define.</summary>
    private const WindowBackdropType UnknownBackdrop = (WindowBackdropType)99;

    /// <summary>Verifies WindowCornerPreference keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WindowCornerPreference_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentWindow(),
            FluentWindow.WindowCornerPreferenceProperty,
            Gen.Enum<WindowCornerPreference>(),
            static (owner, value) => owner.WindowCornerPreference = value,
            static owner => owner.WindowCornerPreference)).IsTrue();

    /// <summary>Verifies WindowBackdropType keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WindowBackdropType_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentWindow(),
            FluentWindow.WindowBackdropTypeProperty,
            Gen.Enum<WindowBackdropType>(),
            static (owner, value) => owner.WindowBackdropType = value,
            static owner => owner.WindowBackdropType)).IsTrue();

    /// <summary>Verifies ExtendsContentIntoTitleBar keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExtendsContentIntoTitleBar_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new FluentWindow(),
            FluentWindow.ExtendsContentIntoTitleBarProperty,
            UiValues.Flag,
            static (owner, value) => owner.ExtendsContentIntoTitleBar = value,
            static owner => owner.ExtendsContentIntoTitleBar)).IsTrue();

    /// <summary>High contrast allows no backdrop.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BackdropFor_HighContrast_IsNone()
    {
        await Assert.That(FluentWindow.BackdropFor(ApplicationTheme.HighContrast, WindowBackdropType.Mica)).IsEqualTo(WindowBackdropType.None);
        await Assert.That(FluentWindow.BackdropFor(ApplicationTheme.Dark, WindowBackdropType.Mica)).IsEqualTo(WindowBackdropType.Mica);
    }

    /// <summary>A window keeps its look when asked for a backdrop Windows cannot show, and owns messages by name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WindowBackdropType_Unknown_KeepsTheWindow()
    {
        var window = new FluentWindow { Name = "owner", ExtendsContentIntoTitleBar = true };
        _ = new WindowInteropHelper(window).EnsureHandle();
        window.WindowBackdropType = UnknownBackdrop;
        var owner = ((ICanShowMessages)window).Owner;
        window.Close();
        await Assert.That(owner == "owner").IsTrue();
    }
}
