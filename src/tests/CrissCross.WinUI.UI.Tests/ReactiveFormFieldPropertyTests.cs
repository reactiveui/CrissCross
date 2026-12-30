// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.UI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
using CrissCross.Reactive.WinUI.UI.Controls;
using FormFieldState = CrissCross.Reactive.FormFieldState;
using ReactiveFormField = CrissCross.Reactive.WinUI.UI.Controls.ReactiveFormField;
using ValidationMessage = CrissCross.Reactive.ValidationMessage;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross;
using CrissCross.WinUI.UI.Controls;
using FormFieldState = CrissCross.FormFieldState;
using ReactiveFormField = CrissCross.WinUI.UI.Controls.ReactiveFormField;
using ValidationMessage = CrissCross.ValidationMessage;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="ReactiveFormField"/>.</summary>
public sealed partial class ReactiveFormFieldPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ReactiveFormField(),
                SettingCheck.Of<ReactiveFormField, object?>(
                    nameof(ReactiveFormField.Header),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.Header = value,
                    static owner => owner.Header),
                SettingCheck.Of<ReactiveFormField, object?>(
                    nameof(ReactiveFormField.Header),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(ReactiveFormField.HeaderProperty, value),
                    static owner => owner.Header),
                SettingCheck.Of<ReactiveFormField, string?>(
                    nameof(ReactiveFormField.HelperText),
                    Gen.String.Null(),
                    static (owner, value) => owner.HelperText = value,
                    static owner => owner.HelperText),
                SettingCheck.Of<ReactiveFormField, string?>(
                    nameof(ReactiveFormField.HelperText),
                    Gen.String.Null(),
                    static (owner, value) => owner.SetValue(ReactiveFormField.HelperTextProperty, value),
                    static owner => owner.HelperText),
                SettingCheck.Of<ReactiveFormField, string?>(
                    nameof(ReactiveFormField.FieldKey),
                    Gen.String.Null(),
                    static (owner, value) => owner.FieldKey = value,
                    static owner => owner.FieldKey),
                SettingCheck.Of<ReactiveFormField, string?>(
                    nameof(ReactiveFormField.FieldKey),
                    Gen.String.Null(),
                    static (owner, value) => owner.SetValue(ReactiveFormField.FieldKeyProperty, value),
                    static owner => owner.FieldKey),
                SettingCheck.Of<ReactiveFormField, FormFieldState>(
                    nameof(ReactiveFormField.State),
                    Gen.Enum<FormFieldState>(),
                    static (owner, value) => owner.State = value,
                    static owner => owner.State),
                SettingCheck.Of<ReactiveFormField, FormFieldState>(
                    nameof(ReactiveFormField.State),
                    Gen.Enum<FormFieldState>(),
                    static (owner, value) => owner.SetValue(ReactiveFormField.StateProperty, value),
                    static owner => owner.State)) > 0)).IsTrue();

    /// <summary>Checks the settings from Messages on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromMessages_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ReactiveFormField(),
                SettingCheck.Of<ReactiveFormField, IEnumerable<ValidationMessage>?>(
                    nameof(ReactiveFormField.Messages),
                    Gen.Select(
                        Gen.String.Null(),
                        Gen.String.Null(),
                        Gen.String.Where(static text => !string.IsNullOrWhiteSpace(text)),
                        static (@fieldKey, @fieldDisplayName, @message) => new ValidationMessage(
                            @fieldKey,
                            @fieldDisplayName,
                            @message)).Array[0, 8].Select(static items => (IEnumerable<ValidationMessage>)items).Null(),
                    static (owner, value) => owner.Messages = value,
                    static owner => owner.Messages),
                SettingCheck.Of<ReactiveFormField, IEnumerable<ValidationMessage>?>(
                    nameof(ReactiveFormField.Messages),
                    Gen.Select(
                        Gen.String.Null(),
                        Gen.String.Null(),
                        Gen.String.Where(static text => !string.IsNullOrWhiteSpace(text)),
                        static (@fieldKey, @fieldDisplayName, @message) => new ValidationMessage(
                            @fieldKey,
                            @fieldDisplayName,
                            @message)).Array[0, 8].Select(static items => (IEnumerable<ValidationMessage>)items).Null(),
                    static (owner, value) => owner.SetValue(ReactiveFormField.MessagesProperty, value),
                    static owner => owner.Messages),
                SettingCheck.Of<ReactiveFormField, bool>(
                    nameof(ReactiveFormField.IsRequired),
                    Gen.Bool,
                    static (owner, value) => owner.IsRequired = value,
                    static owner => owner.IsRequired),
                SettingCheck.Of<ReactiveFormField, bool>(
                    nameof(ReactiveFormField.IsRequired),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(ReactiveFormField.IsRequiredProperty, value),
                    static owner => owner.IsRequired)) > 0)).IsTrue();
}
