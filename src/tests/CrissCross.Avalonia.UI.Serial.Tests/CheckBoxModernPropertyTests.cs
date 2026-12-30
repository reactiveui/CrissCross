// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Animations;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Avalonia.UI.Converters;
using CrissCross.Avalonia.UI.Extensions;
using CrissCross.Avalonia.UI.Storage;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="CheckBoxModern"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class CheckBoxModernPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>The largest number generated.</summary>
    private const int Largest = 1000;

    /// <summary>The longest wait for a disabled box to change, in seconds.</summary>
    private const int DisabledWaitSeconds = 30;

    /// <summary>Checks <c>BoxSize</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BoxSize_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CheckBoxModern()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.BoxSize = value;
                return EqualityComparer<double>.Default.Equals(
                    target.BoxSize,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CheckBoxModern.BoxSizeProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CheckBoxModern.BoxSizeProperty.Name).IsEqualTo(nameof(CheckBoxModern.BoxSize));
    }

    /// <summary>Checks <c>CheckBackground</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CheckBackground_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CheckBoxModern()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.CheckBackground = value;
                return EqualityComparer<global::Avalonia.Media.IBrush>.Default.Equals(
                    target.CheckBackground,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CheckBoxModern.CheckBackgroundProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CheckBoxModern.CheckBackgroundProperty.Name).IsEqualTo(nameof(CheckBoxModern.CheckBackground));
    }

    /// <summary>Checks <c>IsCheckedBackground</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsCheckedBackground_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CheckBoxModern()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsCheckedBackground = value;
                return EqualityComparer<global::Avalonia.Media.IBrush>.Default.Equals(
                    target.IsCheckedBackground,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CheckBoxModern.IsCheckedBackgroundProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CheckBoxModern.IsCheckedBackgroundProperty.Name).IsEqualTo(nameof(CheckBoxModern.IsCheckedBackground));
    }

    /// <summary>Checks <c>CheckedSymbol</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CheckedSymbol_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CheckBoxModern()),
            Gen.OneOf(Enum.GetValues<Icons>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.CheckedSymbol = value;
                return EqualityComparer<Icons>.Default.Equals(
                    target.CheckedSymbol,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CheckBoxModern.CheckedSymbolProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CheckBoxModern.CheckedSymbolProperty.Name).IsEqualTo(nameof(CheckBoxModern.CheckedSymbol));
    }

    /// <summary>Checks a box that stays unusable takes the value <c>DisabledState</c> asks for.</summary>
    /// <param name="state">What the box is to do while unusable.</param>
    /// <param name="isChecked">The value before the box is disabled.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(DisabledState.Checked, false)]
    [Arguments(DisabledState.UnChecked, true)]
    public async Task DisabledBox_TakesTheValueOfItsDisabledState(DisabledState state, bool isChecked)
    {
        var box = new CheckBoxModern { DisabledState = state, IsChecked = isChecked };
        using var host = new ControlHost(box);

        box.IsEnabled = false;

        await Assert.That(() => box.IsChecked).WaitsFor(value => value.IsEqualTo(!isChecked), TimeSpan.FromSeconds(DisabledWaitSeconds));
    }

    /// <summary>Checks <c>DisabledState</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisabledState_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CheckBoxModern()),
            Gen.OneOf(Enum.GetValues<DisabledState>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.DisabledState = value;
                return EqualityComparer<DisabledState>.Default.Equals(
                    target.DisabledState,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CheckBoxModern.DisabledStateProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CheckBoxModern.DisabledStateProperty.Name).IsEqualTo(nameof(CheckBoxModern.DisabledState));
    }

    /// <summary>Checks <c>DockSide</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DockSide_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CheckBoxModern()),
            Gen.OneOf(Enum.GetValues<global::Avalonia.Controls.Dock>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.DockSide = value;
                return EqualityComparer<global::Avalonia.Controls.Dock>.Default.Equals(
                    target.DockSide,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CheckBoxModern.DockSideProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CheckBoxModern.DockSideProperty.Name).IsEqualTo(nameof(CheckBoxModern.DockSide));
    }

    /// <summary>Checks <c>RadioButtonStyle</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RadioButtonStyle_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CheckBoxModern()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.RadioButtonStyle = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.RadioButtonStyle,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CheckBoxModern.RadioButtonStyleProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CheckBoxModern.RadioButtonStyleProperty.Name).IsEqualTo(nameof(CheckBoxModern.RadioButtonStyle));
    }

    /// <summary>Checks <c>Stroke</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Stroke_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CheckBoxModern()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Stroke = value;
                return EqualityComparer<global::Avalonia.Media.IBrush>.Default.Equals(
                    target.Stroke,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CheckBoxModern.StrokeProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CheckBoxModern.StrokeProperty.Name).IsEqualTo(nameof(CheckBoxModern.Stroke));
    }

    /// <summary>Checks <c>StrokeThickness</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StrokeThickness_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CheckBoxModern()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.StrokeThickness = value;
                return EqualityComparer<double>.Default.Equals(
                    target.StrokeThickness,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CheckBoxModern.StrokeThicknessProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CheckBoxModern.StrokeThicknessProperty.Name).IsEqualTo(nameof(CheckBoxModern.StrokeThickness));
    }

    /// <summary>Checks <c>UncheckedSymbol</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UncheckedSymbol_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CheckBoxModern()),
            Gen.OneOf(Enum.GetValues<Icons>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.UncheckedSymbol = value;
                return EqualityComparer<Icons>.Default.Equals(
                    target.UncheckedSymbol,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CheckBoxModern.UncheckedSymbolProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CheckBoxModern.UncheckedSymbolProperty.Name).IsEqualTo(nameof(CheckBoxModern.UncheckedSymbol));
    }

    /// <summary>A disabled box told to ignore it keeps its look.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisabledState_Ignore_LeavesADisabledBoxAlone()
    {
        var box = new CheckBoxModern { IsChecked = true };
        using ControlHost host = new(box);

        box.IsEnabled = false;
        box.IsEnabled = true;
        box.DisabledState = DisabledState.Ignore;
        box.IsEnabled = false;
        var untouched = new CheckBoxModern { DisabledState = DisabledState.Ignore };

        await Assert.That(box.IsChecked).IsTrue();
        await Assert.That(untouched.DisabledState).IsEqualTo(DisabledState.Ignore);
    }
}
