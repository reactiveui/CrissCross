// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using CsCheck;
#if REACTIVELIST_REACTIVE
using Library = CrissCross.Reactive.Avalonia.UI.Controls;
#else
using Library = CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>DateTimeRangePicker</c>.</summary>
public sealed partial class DateTimeRangePickerPropertyTests
{
    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet1() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.DateTimeRangePicker();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.DateTimeRangePicker.StartProperty,
                        static held => held.Start,
                        static (held, value) => held.Start = value,
                        (DateTimeOffset?)DateTimeOffset.UnixEpoch.AddDays(pick)),
                    Registration.Shares(
                        control,
                        Library.DateTimeRangePicker.EndProperty,
                        static held => held.End,
                        static (held, value) => held.End = value,
                        (DateTimeOffset?)DateTimeOffset.UnixEpoch.AddDays(pick)),
                    Registration.Shares(
                        control,
                        Library.DateTimeRangePicker.SelectedPresetProperty,
                        static held => held.SelectedPreset,
                        static (held, value) => held.SelectedPreset = value,
                        Registration.Choice<DateTimeRangePreset>(pick)),
                    Registration.Shares(
                        control,
                        Library.DateTimeRangePicker.RangeLabelProperty,
                        static held => held.RangeLabel,
                        static (held, value) => held.RangeLabel = value,
                        $"value {pick}"),
                    Registration.Shares(
                        control,
                        Library.DateTimeRangePicker.ReferenceTimeProperty,
                        static held => held.ReferenceTime,
                        static (held, value) => held.ReferenceTime = value,
                        DateTimeOffset.UnixEpoch.AddDays(pick)));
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
                var control = new Library.DateTimeRangePicker();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.DateTimeRangePicker.RangeChangedCommandProperty,
                        static held => held.RangeChangedCommand,
                        static (held, value) => held.RangeChangedCommand = value,
                        Registration.Command()));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
