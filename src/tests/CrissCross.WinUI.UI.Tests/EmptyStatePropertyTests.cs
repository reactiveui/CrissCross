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
using EmptyState = CrissCross.Reactive.WinUI.UI.Controls.EmptyState;
using EmptyStateModel = CrissCross.Reactive.EmptyStateModel;
using EmptyStateVariant = CrissCross.Reactive.EmptyStateVariant;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross;
using CrissCross.WinUI.UI.Controls;
using EmptyState = CrissCross.WinUI.UI.Controls.EmptyState;
using EmptyStateModel = CrissCross.EmptyStateModel;
using EmptyStateVariant = CrissCross.EmptyStateVariant;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="EmptyState"/>.</summary>
public sealed partial class EmptyStatePropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new EmptyState(),
                SettingCheck.Of<EmptyState, EmptyStateModel?>(
                    nameof(EmptyState.Model),
                    Gen.Select(
                        Gen.String,
                        Gen.String.Null(),
                        Gen.Enum<EmptyStateVariant>(),
                        Gen.String.Null(),
                        ValidValues.Command.Null(),
                        Gen.String.Null(),
                        ValidValues.Command.Null(),
                        static (@title, @message, @variant, @primaryActionText, @primaryActionCommand, @secondaryActionText, @secondaryActionCommand) => new EmptyStateModel(
                            @title,
                            @message,
                            @variant,
                            @primaryActionText,
                            @primaryActionCommand,
                            @secondaryActionText,
                            @secondaryActionCommand)).Null(),
                    static (owner, value) => owner.Model = value,
                    static owner => owner.Model),
                SettingCheck.Of<EmptyState, EmptyStateModel?>(
                    nameof(EmptyState.Model),
                    Gen.Select(
                        Gen.String,
                        Gen.String.Null(),
                        Gen.Enum<EmptyStateVariant>(),
                        Gen.String.Null(),
                        ValidValues.Command.Null(),
                        Gen.String.Null(),
                        ValidValues.Command.Null(),
                        static (@title, @message, @variant, @primaryActionText, @primaryActionCommand, @secondaryActionText, @secondaryActionCommand) => new EmptyStateModel(
                            @title,
                            @message,
                            @variant,
                            @primaryActionText,
                            @primaryActionCommand,
                            @secondaryActionText,
                            @secondaryActionCommand)).Null(),
                    static (owner, value) => owner.SetValue(EmptyState.ModelProperty, value),
                    static owner => owner.Model)) > 0)).IsTrue();
}
