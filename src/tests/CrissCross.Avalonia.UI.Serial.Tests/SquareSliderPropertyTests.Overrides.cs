// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using Library = CrissCross.Reactive.Avalonia.UI.Controls;
#else
using Library = CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>SquareSlider</c>.</summary>
public sealed partial class SquareSliderPropertyTests
{
    /// <summary>Checks a template with none of the expected parts can be applied again and again.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnApplyTemplate_CopesWithATemplateWithoutParts() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.SquareSlider
                {
                    Template = new global::Avalonia.Controls.Templates.FuncControlTemplate<Library.SquareSlider>(static (_, _) => new global::Avalonia.Controls.Border()),
                };
                using var host = new ControlHost(control);
                control.Template = new global::Avalonia.Controls.Templates.FuncControlTemplate<Library.SquareSlider>(static (_, _) => new global::Avalonia.Controls.Panel());
                control.Width = pick;
                control.ApplyTemplate();
                return control.IsLoaded && Math.Abs(control.Width - pick) < double.Epsilon;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet1() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.SquareSlider();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.SquareSlider.ValueXProperty,
                        static held => held.ValueX,
                        static (held, value) => held.ValueX = value,
                        1D / pick),
                    Registration.Shares(
                        control,
                        Library.SquareSlider.ValueYProperty,
                        static held => held.ValueY,
                        static (held, value) => held.ValueY = value,
                        1D / pick),
                    Registration.Shares(
                        control,
                        Library.SquareSlider.MinimumXProperty,
                        static held => held.MinimumX,
                        static (held, value) => held.MinimumX = value,
                        (double)pick),
                    Registration.Shares(
                        control,
                        Library.SquareSlider.MaximumXProperty,
                        static held => held.MaximumX,
                        static (held, value) => held.MaximumX = value,
                        (double)pick),
                    Registration.Shares(
                        control,
                        Library.SquareSlider.MinimumYProperty,
                        static held => held.MinimumY,
                        static (held, value) => held.MinimumY = value,
                        (double)pick));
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
                var control = new Library.SquareSlider();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.SquareSlider.MaximumYProperty,
                        static held => held.MaximumY,
                        static (held, value) => held.MaximumY = value,
                        (double)pick),
                    Registration.Shares(
                        control,
                        Library.SquareSlider.ThumbSizeProperty,
                        static held => held.ThumbSize,
                        static (held, value) => held.ThumbSize = value,
                        (double)pick),
                    Registration.Shares(
                        control,
                        Library.SquareSlider.ThumbBrushProperty,
                        static held => held.ThumbBrush,
                        static (held, value) => held.ThumbBrush = value,
                        Registration.Brush(pick)));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
