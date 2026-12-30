// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>ReactiveFormField</c>.</summary>
public sealed class ReactiveFormFieldPropertyTests
{
    /// <summary>Verifies Header keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Header_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ReactiveFormField(),
            ReactiveFormField.HeaderProperty,
            UiValues.Content,
            static (owner, value) => owner.Header = value,
            static owner => owner.Header!)).IsTrue();

    /// <summary>Verifies HelperText keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HelperText_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ReactiveFormField(),
            ReactiveFormField.HelperTextProperty,
            UiValues.Text,
            static (owner, value) => owner.HelperText = value,
            static owner => owner.HelperText!)).IsTrue();

    /// <summary>Verifies FieldKey keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FieldKey_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ReactiveFormField(),
            ReactiveFormField.FieldKeyProperty,
            UiValues.Text,
            static (owner, value) => owner.FieldKey = value,
            static owner => owner.FieldKey!)).IsTrue();

    /// <summary>Verifies State keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task State_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ReactiveFormField(),
            ReactiveFormField.StateProperty,
            Gen.Enum<FormFieldState>(),
            static (owner, value) => owner.State = value,
            static owner => owner.State)).IsTrue();

    /// <summary>Verifies Messages keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Messages_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ReactiveFormField(),
            ReactiveFormField.MessagesProperty,
            ObjectValues.Messages,
            static (owner, value) => owner.Messages = value,
            static owner => owner.Messages)).IsTrue();

    /// <summary>Verifies IsRequired keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsRequired_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new ReactiveFormField(),
            ReactiveFormField.IsRequiredProperty,
            UiValues.Flag,
            static (owner, value) => owner.IsRequired = value,
            static owner => owner.IsRequired)).IsTrue();
}
