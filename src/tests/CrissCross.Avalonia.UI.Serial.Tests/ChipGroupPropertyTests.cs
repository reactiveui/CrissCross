// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Animations;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Reactive.Avalonia.UI.Converters;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using CrissCross.Reactive.Avalonia.UI.Storage;
using ReactiveUI;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Animations;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Avalonia.UI.Converters;
using CrissCross.Avalonia.UI.Extensions;
using CrissCross.Avalonia.UI.Storage;
using ReactiveUI;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="ChipGroup"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class ChipGroupPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>Checks <c>SelectionMode</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectionMode_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ChipGroup()),
            Gen.OneOf(Enum.GetValues<ChipGroupSelectionMode>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SelectionMode = value;
                return EqualityComparer<ChipGroupSelectionMode>.Default.Equals(
                    target.SelectionMode,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ChipGroup.SelectionModeProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ChipGroup.SelectionModeProperty.Name).IsEqualTo(nameof(ChipGroup.SelectionMode));
    }

    /// <summary>Checks <c>SelectChipCommand</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectChipCommand_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ChipGroup()),
            Gen.Const(static () => (ICommand)ReactiveCommand.Create(static () => { })),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SelectChipCommand = value;
                return EqualityComparer<ICommand?>.Default.Equals(
                    target.SelectChipCommand,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ChipGroup.SelectChipCommandProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ChipGroup.SelectChipCommandProperty.Name).IsEqualTo(nameof(ChipGroup.SelectChipCommand));
    }

    /// <summary>Checks <c>RemoveChipCommand</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemoveChipCommand_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ChipGroup()),
            Gen.Const(static () => (ICommand)ReactiveCommand.Create(static () => { })),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.RemoveChipCommand = value;
                return EqualityComparer<ICommand?>.Default.Equals(
                    target.RemoveChipCommand,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ChipGroup.RemoveChipCommandProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ChipGroup.RemoveChipCommandProperty.Name).IsEqualTo(nameof(ChipGroup.RemoveChipCommand));
    }
}
