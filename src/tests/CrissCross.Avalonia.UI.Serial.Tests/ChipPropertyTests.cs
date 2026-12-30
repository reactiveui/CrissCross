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

/// <summary>Properties of <see cref="Chip"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class ChipPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>Checks <c>Text</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Text_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Chip()),
            Gen.String.Null(),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Text = value;
                return EqualityComparer<string?>.Default.Equals(
                    target.Text,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Chip.TextProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Chip.TextProperty.Name).IsEqualTo(nameof(Chip.Text));
    }

    /// <summary>Checks <c>Icon</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Chip()),
            Gen.String.Select(static value => (object)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Icon = value;
                return EqualityComparer<object?>.Default.Equals(
                    target.Icon,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Chip.IconProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Chip.IconProperty.Name).IsEqualTo(nameof(Chip.Icon));
    }

    /// <summary>Checks <c>IsSelected</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsSelected_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Chip()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsSelected = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsSelected,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Chip.IsSelectedProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Chip.IsSelectedProperty.Name).IsEqualTo(nameof(Chip.IsSelected));
    }

    /// <summary>Checks <c>IsRemovable</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsRemovable_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Chip()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsRemovable = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsRemovable,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Chip.IsRemovableProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Chip.IsRemovableProperty.Name).IsEqualTo(nameof(Chip.IsRemovable));
    }

    /// <summary>Checks <c>SelectCommand</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectCommand_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Chip()),
            Gen.Const(static () => (ICommand)ReactiveCommand.Create(static () => { })),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SelectCommand = value;
                return EqualityComparer<ICommand?>.Default.Equals(
                    target.SelectCommand,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Chip.SelectCommandProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Chip.SelectCommandProperty.Name).IsEqualTo(nameof(Chip.SelectCommand));
    }

    /// <summary>Checks <c>RemoveCommand</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemoveCommand_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new Chip()),
            Gen.Const(static () => (ICommand)ReactiveCommand.Create(static () => { })),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.RemoveCommand = value;
                return EqualityComparer<ICommand?>.Default.Equals(
                    target.RemoveCommand,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(Chip.RemoveCommandProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(Chip.RemoveCommandProperty.Name).IsEqualTo(nameof(Chip.RemoveCommand));
    }
}
