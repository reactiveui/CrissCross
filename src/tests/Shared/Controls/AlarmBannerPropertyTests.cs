// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Border = CrissCross.Reactive.WinUI.UI.Controls.Border;
using InfoBarSeverity = CrissCross.Reactive.WinUI.UI.Controls.InfoBarSeverity;
using SymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Border = CrissCross.WinUI.UI.Controls.Border;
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

/// <summary>Checks the members of <c>AlarmBanner</c>.</summary>
public sealed partial class AlarmBannerPropertyTests
{
    /// <summary>Verifies IsActive keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsActive_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AlarmBanner(),
            AlarmBanner.IsActiveProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsActive = value,
            static owner => owner.IsActive)).IsTrue();

    /// <summary>Verifies IsClosable keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsClosable_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AlarmBanner(),
            AlarmBanner.IsClosableProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsClosable = value,
            static owner => owner.IsClosable)).IsTrue();

    /// <summary>Verifies Message keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Message_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AlarmBanner(),
            AlarmBanner.MessageProperty,
            UiValues.Text,
            static (owner, value) => owner.Message = value,
            static owner => owner.Message)).IsTrue();

    /// <summary>Verifies Severity keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Severity_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AlarmBanner(),
            AlarmBanner.SeverityProperty,
            Gen.Enum<InfoBarSeverity>(),
            static (owner, value) => owner.Severity = value,
            static owner => owner.Severity)).IsTrue();

    /// <summary>Verifies AcknowledgeText keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AcknowledgeText_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AlarmBanner(),
            AlarmBanner.AcknowledgeTextProperty,
            UiValues.Text,
            static (owner, value) => owner.AcknowledgeText = value,
            static owner => owner.AcknowledgeText)).IsTrue();

    /// <summary>Verifies IsAcknowledgeVisible keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsAcknowledgeVisible_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new AlarmBanner(),
            AlarmBanner.IsAcknowledgeVisibleProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsAcknowledgeVisible = value,
            static owner => owner.IsAcknowledgeVisible)).IsTrue();
}
