// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using CsCheck;
#if REACTIVELIST_REACTIVE
using Library = CrissCross.Reactive.Avalonia.UI.Controls;
#else
using Library = CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>CommandButton</c>.</summary>
public sealed partial class CommandButtonPropertyTests
{
    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet1() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.CommandButton();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.CommandButton.StateProperty,
                        static held => held.State,
                        static (held, value) => held.State = value,
                        Registration.Choice<CommandButtonState>(pick)),
                    Registration.Shares(
                        control,
                        Library.CommandButton.IsExecutingProperty,
                        static held => held.IsExecuting,
                        static (held, value) => held.IsExecuting = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.CommandButton.ProgressProperty,
                        static held => held.Progress,
                        static (held, value) => held.Progress = value,
                        (double?)(double)pick),
                    Registration.Shares(
                        control,
                        Library.CommandButton.ExecutingContentProperty,
                        static held => held.ExecutingContent,
                        static (held, value) => held.ExecutingContent = value,
                        Registration.Text(pick)),
                    Registration.Shares(
                        control,
                        Library.CommandButton.ErrorContentProperty,
                        static held => held.ErrorContent,
                        static (held, value) => held.ErrorContent = value,
                        Registration.Text(pick)));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet2() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.CommandButton();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.CommandButton.IconProperty,
                        static held => held.Icon,
                        static (held, value) => held.Icon = value,
                        Registration.Glyph()),
                    Registration.Shares(
                        control,
                        Library.CommandButton.AppearanceProperty,
                        static held => held.Appearance,
                        static (held, value) => held.Appearance = value,
                        Registration.Choice<Library.ControlAppearance>(pick)),
                    Registration.Shares(
                        control,
                        Library.CommandButton.MouseOverBackgroundProperty,
                        static held => held.MouseOverBackground,
                        static (held, value) => held.MouseOverBackground = value,
                        Registration.Brush(pick)),
                    Registration.Shares(
                        control,
                        Library.CommandButton.MouseOverBorderBrushProperty,
                        static held => held.MouseOverBorderBrush,
                        static (held, value) => held.MouseOverBorderBrush = value,
                        Registration.Brush(pick)),
                    Registration.Shares(
                        control,
                        Library.CommandButton.MouseOverForegroundProperty,
                        static held => held.MouseOverForeground,
                        static (held, value) => held.MouseOverForeground = value,
                        Registration.Brush(pick)));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet3() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.CommandButton();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.CommandButton.PressedForegroundProperty,
                        static held => held.PressedForeground,
                        static (held, value) => held.PressedForeground = value,
                        Registration.Brush(pick)),
                    Registration.Shares(
                        control,
                        Library.CommandButton.PressedBackgroundProperty,
                        static held => held.PressedBackground,
                        static (held, value) => held.PressedBackground = value,
                        Registration.Brush(pick)),
                    Registration.Shares(
                        control,
                        Library.CommandButton.PressedBorderBrushProperty,
                        static held => held.PressedBorderBrush,
                        static (held, value) => held.PressedBorderBrush = value,
                        Registration.Brush(pick)),
                    Registration.Shares(
                        control,
                        Library.CommandButton.CornerRadiusProperty,
                        static held => held.CornerRadius,
                        static (held, value) => held.CornerRadius = value,
                        new(pick)));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
