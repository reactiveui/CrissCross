// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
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
using ValidationMessage = CrissCross.Reactive.ValidationMessage;
using ValidationSummary = CrissCross.Reactive.WinUI.UI.Controls.ValidationSummary;
using ValidationSummaryState = CrissCross.Reactive.ValidationSummaryState;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross;
using CrissCross.WinUI.UI.Controls;
using ValidationMessage = CrissCross.ValidationMessage;
using ValidationSummary = CrissCross.WinUI.UI.Controls.ValidationSummary;
using ValidationSummaryState = CrissCross.ValidationSummaryState;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="ValidationSummary"/>.</summary>
public sealed class ValidationSummaryPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ValidationSummary(),
                SettingCheck.Of<ValidationSummary, ValidationSummaryState?>(
                    nameof(ValidationSummary.SummaryState),
                    Gen.Select(
                        Gen.String.Null(),
                        Gen.String.Null(),
                        Gen.String.Where(static text => !string.IsNullOrWhiteSpace(text)),
                        static (@fieldKey, @fieldDisplayName, @message) => new ValidationMessage(
                            @fieldKey,
                            @fieldDisplayName,
                            @message)).Array[0, 8].Select(static items => (IEnumerable<ValidationMessage>)items).Null().Select(static @messages => new ValidationSummaryState(@messages)).Null(),
                    static (owner, value) => owner.SummaryState = value,
                    static owner => owner.SummaryState),
                SettingCheck.Of<ValidationSummary, ValidationSummaryState?>(
                    nameof(ValidationSummary.SummaryState),
                    Gen.Select(
                        Gen.String.Null(),
                        Gen.String.Null(),
                        Gen.String.Where(static text => !string.IsNullOrWhiteSpace(text)),
                        static (@fieldKey, @fieldDisplayName, @message) => new ValidationMessage(
                            @fieldKey,
                            @fieldDisplayName,
                            @message)).Array[0, 8].Select(static items => (IEnumerable<ValidationMessage>)items).Null().Select(static @messages => new ValidationSummaryState(@messages)).Null(),
                    static (owner, value) => owner.SetValue(ValidationSummary.SummaryStateProperty, value),
                    static owner => owner.SummaryState),
                SettingCheck.Of<ValidationSummary, ICommand?>(
                    nameof(ValidationSummary.NavigateToFieldCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.NavigateToFieldCommand = value,
                    static owner => owner.NavigateToFieldCommand),
                SettingCheck.Of<ValidationSummary, ICommand?>(
                    nameof(ValidationSummary.NavigateToFieldCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SetValue(ValidationSummary.NavigateToFieldCommandProperty, value),
                    static owner => owner.NavigateToFieldCommand)) > 0)).IsTrue();
}
