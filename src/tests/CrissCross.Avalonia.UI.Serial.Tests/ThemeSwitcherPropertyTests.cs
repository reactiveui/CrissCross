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

/// <summary>Properties of <see cref="ThemeSwitcher"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class ThemeSwitcherPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>Checks <c>SelectedChoice</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedChoice_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ThemeSwitcher()),
            Gen.OneOf(Enum.GetValues<ThemeChoice>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SelectedChoice = value;
                return EqualityComparer<ThemeChoice>.Default.Equals(
                    target.SelectedChoice,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ThemeSwitcher.SelectedChoiceProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ThemeSwitcher.SelectedChoiceProperty.Name).IsEqualTo(nameof(ThemeSwitcher.SelectedChoice));
    }

    /// <summary>Checks <c>SystemChoice</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SystemChoice_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ThemeSwitcher()),
            Gen.OneOf(Enum.GetValues<ThemeChoice>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SystemChoice = value;
                return EqualityComparer<ThemeChoice>.Default.Equals(
                    target.SystemChoice,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ThemeSwitcher.SystemChoiceProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ThemeSwitcher.SystemChoiceProperty.Name).IsEqualTo(nameof(ThemeSwitcher.SystemChoice));
    }

    /// <summary>Checks <c>SupportsHighContrast</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SupportsHighContrast_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ThemeSwitcher()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SupportsHighContrast = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.SupportsHighContrast,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ThemeSwitcher.SupportsHighContrastProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ThemeSwitcher.SupportsHighContrastProperty.Name).IsEqualTo(nameof(ThemeSwitcher.SupportsHighContrast));
    }

    /// <summary>Checks <c>ThemeChangedCommand</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ThemeChangedCommand_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ThemeSwitcher()),
            Gen.Const(static () => (ICommand)ReactiveCommand.Create(static () => { })),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ThemeChangedCommand = value;
                return EqualityComparer<ICommand?>.Default.Equals(
                    target.ThemeChangedCommand,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ThemeSwitcher.ThemeChangedCommandProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ThemeSwitcher.ThemeChangedCommandProperty.Name).IsEqualTo(nameof(ThemeSwitcher.ThemeChangedCommand));
    }
}
