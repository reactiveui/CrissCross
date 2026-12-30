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
using CommandButton = CrissCross.Reactive.WinUI.UI.Controls.CommandButton;
using CommandButtonState = CrissCross.Reactive.CommandButtonState;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross;
using CrissCross.WinUI.UI.Controls;
using CommandButton = CrissCross.WinUI.UI.Controls.CommandButton;
using CommandButtonState = CrissCross.CommandButtonState;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="CommandButton"/>.</summary>
public sealed partial class CommandButtonPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new CommandButton(),
                SettingCheck.Of<CommandButton, CommandButtonState>(
                    nameof(CommandButton.State),
                    Gen.Enum<CommandButtonState>(),
                    static (owner, value) => owner.State = value,
                    static owner => owner.State),
                SettingCheck.Of<CommandButton, CommandButtonState>(
                    nameof(CommandButton.State),
                    Gen.Enum<CommandButtonState>(),
                    static (owner, value) => owner.SetValue(CommandButton.StateProperty, value),
                    static owner => owner.State),
                SettingCheck.Of<CommandButton, double?>(
                    nameof(CommandButton.Progress),
                    ValidValues.Number.Nullable(),
                    static (owner, value) => owner.Progress = value,
                    static owner => owner.Progress),
                SettingCheck.Of<CommandButton, double?>(
                    nameof(CommandButton.Progress),
                    ValidValues.Number.Nullable(),
                    static (owner, value) => owner.SetValue(CommandButton.ProgressProperty, value),
                    static owner => owner.Progress),
                SettingCheck.Of<CommandButton, object?>(
                    nameof(CommandButton.ExecutingContent),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.ExecutingContent = value,
                    static owner => owner.ExecutingContent),
                SettingCheck.Of<CommandButton, object?>(
                    nameof(CommandButton.ExecutingContent),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(CommandButton.ExecutingContentProperty, value),
                    static owner => owner.ExecutingContent)) > 0)).IsTrue();

    /// <summary>Checks IsExecuting, which also changes other settings, on its own.</summary>
    /// <returns>A task that completes with the check.</returns>
    [Test]
    public async Task IsExecuting_KeepsItsValue() =>
        await Assert.That((SettingCheck.Holds(
                static () => new CommandButton(),
                SettingCheck.Of<CommandButton, bool>(
                    nameof(CommandButton.IsExecuting),
                    Gen.Bool,
                    static (owner, value) => owner.IsExecuting = value,
                    static owner => owner.IsExecuting),
                SettingCheck.Of<CommandButton, bool>(
                    nameof(CommandButton.IsExecuting),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(CommandButton.IsExecutingProperty, value),
                    static owner => owner.IsExecuting)) > 0)).IsTrue();

    /// <summary>Checks the settings from ErrorContent on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromErrorContent_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new CommandButton(),
                SettingCheck.Of<CommandButton, object?>(
                    nameof(CommandButton.ErrorContent),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.ErrorContent = value,
                    static owner => owner.ErrorContent),
                SettingCheck.Of<CommandButton, object?>(
                    nameof(CommandButton.ErrorContent),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(CommandButton.ErrorContentProperty, value),
                    static owner => owner.ErrorContent)) > 0)).IsTrue();
}
