// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Border = CrissCross.Reactive.WinUI.UI.Controls.Border;
using InfoBadge = CrissCross.Reactive.WinUI.UI.Controls.InfoBadge;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Border = CrissCross.WinUI.UI.Controls.Border;
using InfoBadge = CrissCross.WinUI.UI.Controls.InfoBadge;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>InfoBadge</c>.</summary>
public sealed class InfoBadgePropertyTests
{
    /// <summary>Verifies Severity keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Severity_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new InfoBadge(),
            InfoBadge.SeverityProperty,
            Gen.Enum<InfoBadgeSeverity>(),
            static (owner, value) => owner.Severity = value,
            static owner => owner.Severity)).IsTrue();

    /// <summary>Verifies Value keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Value_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new InfoBadge(),
            InfoBadge.ValueProperty,
            UiValues.Text,
            static (owner, value) => owner.Value = value,
            static owner => owner.Value)).IsTrue();

    /// <summary>Verifies CornerRadius keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CornerRadius_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new InfoBadge(),
            InfoBadge.CornerRadiusProperty,
            UiValues.Corners,
            static (owner, value) => owner.CornerRadius = value,
            static owner => owner.CornerRadius)).IsTrue();

    /// <summary>Verifies Icon keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new InfoBadge(),
            InfoBadge.IconProperty,
            ObjectValues.Icons,
            static (owner, value) => owner.Icon = value,
            static owner => owner.Icon)).IsTrue();
}
