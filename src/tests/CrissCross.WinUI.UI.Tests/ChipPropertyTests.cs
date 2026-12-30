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
using Chip = CrissCross.Reactive.WinUI.UI.Controls.Chip;
using ChipModel = CrissCross.Reactive.ChipModel;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross;
using CrissCross.WinUI.UI.Controls;
using Chip = CrissCross.WinUI.UI.Controls.Chip;
using ChipModel = CrissCross.ChipModel;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="Chip"/>.</summary>
public sealed partial class ChipPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new Chip(),
                SettingCheck.Of<Chip, string?>(nameof(Chip.Text), Gen.String.Null(), static (owner, value) => owner.Text = value, static owner => owner.Text),
                SettingCheck.Of<Chip, string?>(nameof(Chip.Text), Gen.String.Null(), static (owner, value) => owner.SetValue(Chip.TextProperty, value), static owner => owner.Text),
                SettingCheck.Of<Chip, object?>(
                    nameof(Chip.Icon),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.Icon = value,
                    static owner => owner.Icon),
                SettingCheck.Of<Chip, object?>(
                    nameof(Chip.Icon),
                    Gen.String.Select(static text => (object)text).Null(),
                    static (owner, value) => owner.SetValue(Chip.IconProperty, value),
                    static owner => owner.Icon),
                SettingCheck.Of<Chip, bool>(nameof(Chip.IsSelected), Gen.Bool, static (owner, value) => owner.IsSelected = value, static owner => owner.IsSelected),
                SettingCheck.Of<Chip, bool>(
                    nameof(Chip.IsSelected),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(Chip.IsSelectedProperty, value),
                    static owner => owner.IsSelected),
                SettingCheck.Of<Chip, bool>(nameof(Chip.IsRemovable), Gen.Bool, static (owner, value) => owner.IsRemovable = value, static owner => owner.IsRemovable),
                SettingCheck.Of<Chip, bool>(
                    nameof(Chip.IsRemovable),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(Chip.IsRemovableProperty, value),
                    static owner => owner.IsRemovable),
                SettingCheck.Of<Chip, ICommand?>(
                    nameof(Chip.SelectCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SelectCommand = value,
                    static owner => owner.SelectCommand),
                SettingCheck.Of<Chip, ICommand?>(
                    nameof(Chip.SelectCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SetValue(Chip.SelectCommandProperty, value),
                    static owner => owner.SelectCommand)) > 0)).IsTrue();

    /// <summary>Checks Model, which also changes other settings, on its own.</summary>
    /// <returns>A task that completes with the check.</returns>
    [Test]
    public async Task Model_KeepsItsValue() =>
        await Assert.That((SettingCheck.Holds(
                static () => new Chip(),
                SettingCheck.Of<Chip, ChipModel?>(
                    nameof(Chip.Model),
                    Gen.Select(Gen.String, Gen.String, static (@key, @text) => new ChipModel(@key, @text)).Null(),
                    static (owner, value) => owner.Model = value,
                    static owner => owner.Model),
                SettingCheck.Of<Chip, ChipModel?>(
                    nameof(Chip.Model),
                    Gen.Select(Gen.String, Gen.String, static (@key, @text) => new ChipModel(@key, @text)).Null(),
                    static (owner, value) => owner.SetValue(Chip.ModelProperty, value),
                    static owner => owner.Model)) > 0)).IsTrue();

    /// <summary>Checks the settings from RemoveCommand on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromRemoveCommand_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new Chip(),
                SettingCheck.Of<Chip, ICommand?>(
                    nameof(Chip.RemoveCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.RemoveCommand = value,
                    static owner => owner.RemoveCommand),
                SettingCheck.Of<Chip, ICommand?>(
                    nameof(Chip.RemoveCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SetValue(Chip.RemoveCommandProperty, value),
                    static owner => owner.RemoveCommand)) > 0)).IsTrue();
}
