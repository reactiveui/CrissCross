// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using StackPanel = CrissCross.Reactive.WinUI.UI.Controls.StackPanel;
using Window = CrissCross.Reactive.WinUI.UI.Controls.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using StackPanel = CrissCross.WinUI.UI.Controls.StackPanel;
using Window = CrissCross.WinUI.UI.Controls.Window;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Controls;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Controls;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>CheckBoxModern</c>.</summary>
public sealed partial class CheckBoxModernPropertyTests
{
    /// <summary>Verifies AutoTextFontSize keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AutoTextFontSize_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CheckBoxModern(),
            CheckBoxModern.AutoTextFontSizeProperty,
            UiValues.Flag,
            static (owner, value) => owner.AutoTextFontSize = value,
            static owner => owner.AutoTextFontSize)).IsTrue();

    /// <summary>Verifies BoxSize keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BoxSize_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CheckBoxModern(),
            CheckBoxModern.BoxSizeProperty,
            UiValues.Number,
            static (owner, value) => owner.BoxSize = value,
            static owner => owner.BoxSize)).IsTrue();

    /// <summary>Verifies CheckBackground keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CheckBackground_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CheckBoxModern(),
            CheckBoxModern.CheckBackgroundProperty,
            UiValues.Paint,
            static (owner, value) => owner.CheckBackground = value,
            static owner => owner.CheckBackground)).IsTrue();

    /// <summary>Verifies IsCheckedBackground keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsCheckedBackground_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CheckBoxModern(),
            CheckBoxModern.IsCheckedBackgroundProperty,
            UiValues.Paint,
            static (owner, value) => owner.IsCheckedBackground = value,
            static owner => owner.IsCheckedBackground)).IsTrue();

    /// <summary>Verifies CheckBoxTickFontSize keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CheckBoxTickFontSize_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CheckBoxModern(),
            CheckBoxModern.CheckBoxTickFontSizeProperty,
            UiValues.Number,
            static (owner, value) => owner.CheckBoxTickFontSize = value,
            static owner => owner.CheckBoxTickFontSize)).IsTrue();

    /// <summary>Verifies Checked keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Checked_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CheckBoxModern(),
            CheckBoxModern.CheckedProperty,
            UiValues.Flag,
            static (owner, value) => owner.Checked = value,
            static owner => owner.Checked)).IsTrue();

    /// <summary>Verifies CheckedSymbol keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CheckedSymbol_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CheckBoxModern(),
            CheckBoxModern.CheckedSymbolProperty,
            Gen.Enum<Icons>(),
            static (owner, value) => owner.CheckedSymbol = value,
            static owner => owner.CheckedSymbol)).IsTrue();

    /// <summary>Verifies DisabledState keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisabledState_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CheckBoxModern(),
            CheckBoxModern.DisabledStateProperty,
            Gen.Enum<DisabledState>(),
            static (owner, value) => owner.DisabledState = value,
            static owner => owner.DisabledState)).IsTrue();

    /// <summary>Verifies DockSide keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DockSide_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CheckBoxModern(),
            CheckBoxModern.DockSideProperty,
            Gen.Enum<Dock>(),
            static (owner, value) => owner.DockSide = value,
            static owner => owner.DockSide)).IsTrue();

    /// <summary>Verifies RadioButtonStyle keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RadioButtonStyle_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CheckBoxModern(),
            CheckBoxModern.RadioButtonStyleProperty,
            UiValues.Flag,
            static (owner, value) => owner.RadioButtonStyle = value,
            static owner => owner.RadioButtonStyle)).IsTrue();

    /// <summary>Verifies Stroke keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Stroke_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CheckBoxModern(),
            CheckBoxModern.StrokeProperty,
            UiValues.Paint,
            static (owner, value) => owner.Stroke = value,
            static owner => owner.Stroke)).IsTrue();

    /// <summary>Verifies StrokeThickness keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StrokeThickness_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CheckBoxModern(),
            CheckBoxModern.StrokeThicknessProperty,
            UiValues.Number,
            static (owner, value) => owner.StrokeThickness = value,
            static owner => owner.StrokeThickness)).IsTrue();

    /// <summary>Verifies Text keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Text_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CheckBoxModern(),
            CheckBoxModern.TextProperty,
            UiValues.Text,
            static (owner, value) => owner.Text = value,
            static owner => owner.Text)).IsTrue();

    /// <summary>Verifies TickText reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TickText_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new CheckBoxModern(),
            CheckBoxModern.TickTextProperty,
            static owner => owner.TickText)).IsTrue();

    /// <summary>Verifies TriggerDisabled keeps each value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TriggerDisabled_KeepsTheValue() =>
        await Assert.That(await UiProperty.Keeps(
            static () => new CheckBoxModern(),
            UiValues.Flag,
            static (owner, value) => owner.TriggerDisabled = value,
            static owner => owner.TriggerDisabled)).IsTrue();

    /// <summary>Verifies UncheckedSymbol keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UncheckedSymbol_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CheckBoxModern(),
            CheckBoxModern.UncheckedSymbolProperty,
            Gen.Enum<Icons>(),
            static (owner, value) => owner.UncheckedSymbol = value,
            static owner => owner.UncheckedSymbol)).IsTrue();

    /// <summary>Verifies WarningVisible reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WarningVisible_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new CheckBoxModern(),
            CheckBoxModern.WarningVisibleProperty,
            static owner => owner.WarningVisible)).IsTrue();
}
