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

/// <summary>Tests for <c>ThumbRate</c>.</summary>
public sealed partial class ThumbRatePropertyTests
{
    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet1() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.ThumbRate();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.ThumbRate.StateProperty,
                        static held => held.State,
                        static (held, value) => held.State = value,
                        Registration.Choice<Library.ThumbRateState>(pick)),
                    Registration.Shares(
                        control,
                        Library.ThumbRate.ThumbUpCommandProperty,
                        static held => held.ThumbUpCommand,
                        static (held, value) => held.ThumbUpCommand = value,
                        Registration.Command()),
                    Registration.Shares(
                        control,
                        Library.ThumbRate.ThumbDownCommandProperty,
                        static held => held.ThumbDownCommand,
                        static (held, value) => held.ThumbDownCommand = value,
                        Registration.Command()),
                    Registration.Shares(
                        control,
                        Library.ThumbRate.ThumbSizeProperty,
                        static held => held.ThumbSize,
                        static (held, value) => held.ThumbSize = value,
                        (double)pick),
                    Registration.Shares(
                        control,
                        Library.ThumbRate.SelectedBrushProperty,
                        static held => held.SelectedBrush,
                        static (held, value) => held.SelectedBrush = value,
                        Registration.Brush(pick)));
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
                var control = new Library.ThumbRate();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.ThumbRate.UnselectedBrushProperty,
                        static held => held.UnselectedBrush,
                        static (held, value) => held.UnselectedBrush = value,
                        Registration.Brush(pick)));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
