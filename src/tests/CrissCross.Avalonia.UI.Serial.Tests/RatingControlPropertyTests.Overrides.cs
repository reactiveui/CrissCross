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

/// <summary>Tests for <c>RatingControl</c>.</summary>
public sealed partial class RatingControlPropertyTests
{
    /// <summary>Checks a template with none of the expected parts can be applied again and again.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnApplyTemplate_CopesWithATemplateWithoutParts() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.RatingControl
                {
                    Template = new global::Avalonia.Controls.Templates.FuncControlTemplate<Library.RatingControl>(static (_, _) => new global::Avalonia.Controls.Border()),
                };
                using var host = new ControlHost(control);
                control.Template = new global::Avalonia.Controls.Templates.FuncControlTemplate<Library.RatingControl>(static (_, _) => new global::Avalonia.Controls.Panel());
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
                var control = new Library.RatingControl();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.RatingControl.ValueProperty,
                        static held => held.Value,
                        static (held, value) => held.Value = value,
                        pick % Registration.Samples),
                    Registration.Shares(
                        control,
                        Library.RatingControl.MaxRatingProperty,
                        static held => held.MaxRating,
                        static (held, value) => held.MaxRating = value,
                        pick),
                    Registration.Shares(
                        control,
                        Library.RatingControl.HalfStarEnabledProperty,
                        static held => held.HalfStarEnabled,
                        static (held, value) => held.HalfStarEnabled = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.RatingControl.StarSizeProperty,
                        static held => held.StarSize,
                        static (held, value) => held.StarSize = value,
                        (double)pick),
                    Registration.Shares(
                        control,
                        Library.RatingControl.StarSpacingProperty,
                        static held => held.StarSpacing,
                        static (held, value) => held.StarSpacing = value,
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
                var control = new Library.RatingControl();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.RatingControl.FilledBrushProperty,
                        static held => held.FilledBrush,
                        static (held, value) => held.FilledBrush = value,
                        Registration.Brush(pick)),
                    Registration.Shares(
                        control,
                        Library.RatingControl.UnfilledBrushProperty,
                        static held => held.UnfilledBrush,
                        static (held, value) => held.UnfilledBrush = value,
                        Registration.Brush(pick)),
                    Registration.Shares(
                        control,
                        Library.RatingControl.IsReadOnlyProperty,
                        static held => held.IsReadOnly,
                        static (held, value) => held.IsReadOnly = value,
                        Registration.Flag(pick)));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
