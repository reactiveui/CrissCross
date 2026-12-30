// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Border = CrissCross.Reactive.WinUI.UI.Controls.Border;
using InfoBar = CrissCross.Reactive.WinUI.UI.Controls.InfoBar;
using InfoBarSeverity = CrissCross.Reactive.WinUI.UI.Controls.InfoBarSeverity;
using SymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Border = CrissCross.WinUI.UI.Controls.Border;
using InfoBar = CrissCross.WinUI.UI.Controls.InfoBar;
using InfoBarSeverity = CrissCross.WinUI.UI.Controls.InfoBarSeverity;
using SymbolIcon = CrissCross.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>InfoBar</c>.</summary>
public sealed class InfoBarPropertyTests
{
    /// <summary>Verifies IsClosable keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsClosable_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new InfoBar(),
            InfoBar.IsClosableProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsClosable = value,
            static owner => owner.IsClosable)).IsTrue();

    /// <summary>Verifies IsOpen keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsOpen_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new InfoBar(),
            InfoBar.IsOpenProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsOpen = value,
            static owner => owner.IsOpen)).IsTrue();

    /// <summary>Verifies Title keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Title_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new InfoBar(),
            InfoBar.TitleProperty,
            UiValues.Text,
            static (owner, value) => owner.Title = value,
            static owner => owner.Title)).IsTrue();

    /// <summary>Verifies Message keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Message_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new InfoBar(),
            InfoBar.MessageProperty,
            UiValues.Text,
            static (owner, value) => owner.Message = value,
            static owner => owner.Message)).IsTrue();

    /// <summary>Verifies Severity keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Severity_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new InfoBar(),
            InfoBar.SeverityProperty,
            Gen.Enum<InfoBarSeverity>(),
            static (owner, value) => owner.Severity = value,
            static owner => owner.Severity)).IsTrue();
}
