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
using ChipGroup = CrissCross.Reactive.WinUI.UI.Controls.ChipGroup;
using ChipGroupSelectionMode = CrissCross.Reactive.ChipGroupSelectionMode;
using ChipGroupState = CrissCross.Reactive.ChipGroupState;
using ChipModel = CrissCross.Reactive.ChipModel;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross;
using CrissCross.WinUI.UI.Controls;
using ChipGroup = CrissCross.WinUI.UI.Controls.ChipGroup;
using ChipGroupSelectionMode = CrissCross.ChipGroupSelectionMode;
using ChipGroupState = CrissCross.ChipGroupState;
using ChipModel = CrissCross.ChipModel;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="ChipGroup"/>.</summary>
public sealed class ChipGroupPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ChipGroup(),
                SettingCheck.Of<ChipGroup, ChipGroupSelectionMode>(
                    nameof(ChipGroup.SelectionMode),
                    Gen.Enum<ChipGroupSelectionMode>(),
                    static (owner, value) => owner.SelectionMode = value,
                    static owner => owner.SelectionMode),
                SettingCheck.Of<ChipGroup, ChipGroupSelectionMode>(
                    nameof(ChipGroup.SelectionMode),
                    Gen.Enum<ChipGroupSelectionMode>(),
                    static (owner, value) => owner.SetValue(ChipGroup.SelectionModeProperty, value),
                    static owner => owner.SelectionMode),
                SettingCheck.Of<ChipGroup, ICommand?>(
                    nameof(ChipGroup.SelectChipCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SelectChipCommand = value,
                    static owner => owner.SelectChipCommand),
                SettingCheck.Of<ChipGroup, ICommand?>(
                    nameof(ChipGroup.SelectChipCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SetValue(ChipGroup.SelectChipCommandProperty, value),
                    static owner => owner.SelectChipCommand)) > 0)).IsTrue();

    /// <summary>Checks GroupState, which also changes other settings, on its own.</summary>
    /// <returns>A task that completes with the check.</returns>
    [Test]
    public async Task GroupState_KeepsItsValue() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ChipGroup(),
                SettingCheck.Of<ChipGroup, ChipGroupState?>(
                    nameof(ChipGroup.GroupState),
                    Gen.Select(
                        Gen.String,
                        Gen.String,
                        static (@key, @text) => new ChipModel(
                            @key,
                            @text)).Array[0, 8].Select(static items => (IEnumerable<ChipModel>)items).Select(static @chips => new ChipGroupState(@chips)).Null(),
                    static (owner, value) => owner.GroupState = value,
                    static owner => owner.GroupState),
                SettingCheck.Of<ChipGroup, ChipGroupState?>(
                    nameof(ChipGroup.GroupState),
                    Gen.Select(
                        Gen.String,
                        Gen.String,
                        static (@key, @text) => new ChipModel(
                            @key,
                            @text)).Array[0, 8].Select(static items => (IEnumerable<ChipModel>)items).Select(static @chips => new ChipGroupState(@chips)).Null(),
                    static (owner, value) => owner.SetValue(ChipGroup.GroupStateProperty, value),
                    static owner => owner.GroupState)) > 0)).IsTrue();

    /// <summary>Checks the settings from RemoveChipCommand on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromRemoveChipCommand_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ChipGroup(),
                SettingCheck.Of<ChipGroup, ICommand?>(
                    nameof(ChipGroup.RemoveChipCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.RemoveChipCommand = value,
                    static owner => owner.RemoveChipCommand),
                SettingCheck.Of<ChipGroup, ICommand?>(
                    nameof(ChipGroup.RemoveChipCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SetValue(ChipGroup.RemoveChipCommandProperty, value),
                    static owner => owner.RemoveChipCommand)) > 0)).IsTrue();
}
