// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiNativeControlCompositionFixtures;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>DateTimeRangePicker</c>.</summary>
public sealed class DateTimeRangePickerTests
{
    /// <summary>Verifies DateTimeRangePicker renders native inputs, blocks invalid ranges, and emits valid ranges.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task DateTimeRangePicker_ValidatesInputsAndInvokesRangeCommand()
    {
        var command = new CaptureCommand();
        var picker = new DateTimeRangePicker { Range = new(RangeStart, RangeEnd, DateTimeRangePreset.Custom, ShiftWindowLabel), ApplyRangeCommand = command };
        var datePickers = FindDescendants<DatePicker>(picker);
        var timePickers = FindDescendants<TimePicker>(picker);
        var applyButton = GetSingle(FindDescendants<Button>(picker));

        datePickers[1].Date = RangeStart.Date.AddDays(-1);
        var invalidApplied = picker.ApplyCurrentRange();
        var invalidCommandParameter = command.LastParameter;

        datePickers[1].Date = RangeEnd.Date;
        timePickers[1].Time = RangeEnd.TimeOfDay;
        var validApplied = picker.ApplyCurrentRange();
        var appliedRange = (DateTimeRange?)command.LastParameter;

        await Assert.That(datePickers.Count).IsEqualTo(EndpointInputCount);
        await Assert.That(timePickers.Count).IsEqualTo(EndpointInputCount);
        await Assert.That(applyButton.Text).IsEqualTo("Apply range");
        await Assert.That(invalidApplied).IsFalse();
        await Assert.That(invalidCommandParameter).IsNull();
        await Assert.That(validApplied).IsTrue();
        await Assert.That(appliedRange?.IsValid).IsTrue();
        await Assert.That(appliedRange?.Start).IsEqualTo(RangeStart);
        await Assert.That(appliedRange?.End).IsEqualTo(RangeEnd);
    }

    /// <summary>Verifies clearing native range inputs preserves null endpoints and prevents invalid apply.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task DateTimeRangePicker_ClearingNativeInputsPreservesNullAndDisablesApply()
    {
        var command = new CaptureCommand();
        var picker = new DateTimeRangePicker { Range = new(RangeStart, RangeEnd, DateTimeRangePreset.Custom, ShiftWindowLabel), ApplyRangeCommand = command };
        var datePickers = FindDescendants<DatePicker>(picker);
        var timePickers = FindDescendants<TimePicker>(picker);
        var applyButton = GetSingle(FindDescendants<Button>(picker));

        datePickers[0].Date = null;
        timePickers[0].Time = null;
        var applied = picker.ApplyCurrentRange();

        await Assert.That(datePickers.Count).IsEqualTo(EndpointInputCount);
        await Assert.That(timePickers.Count).IsEqualTo(EndpointInputCount);
        await Assert.That(applied).IsFalse();
        await Assert.That(picker.Range?.Start).IsNull();
        await Assert.That(picker.Range?.End).IsEqualTo(RangeEnd);
        await Assert.That(picker.Range?.IsValid).IsFalse();
        await Assert.That(applyButton.IsEnabled).IsFalse();
        await Assert.That(command.LastParameter).IsNull();
    }

    /// <summary>Verifies DateTimeRangePicker updates apply availability when the caller command availability changes.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task DateTimeRangePicker_TracksApplyCommandCanExecuteChanges()
    {
        var command = new CaptureCommand { CanExecuteResult = false };
        var picker = new DateTimeRangePicker { Range = new(RangeStart, RangeEnd, DateTimeRangePreset.Custom, ShiftWindowLabel), ApplyRangeCommand = command };
        var applyButton = GetSingle(FindDescendants<Button>(picker));

        command.CanExecuteResult = true;
        command.RaiseCanExecuteChanged();
        var enabledAfterCommandChange = applyButton.IsEnabled;

        command.CanExecuteResult = false;
        command.RaiseCanExecuteChanged();

        await Assert.That(enabledAfterCommandChange).IsTrue();
        await Assert.That(applyButton.IsEnabled).IsFalse();
    }

    /// <summary>Verifies DateTimeRangePicker preserves distinct start and end offsets.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task DateTimeRangePicker_PreservesMixedEndpointOffsets()
    {
        var command = new CaptureCommand();
        var endOffset = TimeSpan.FromHours(MixedRangeEndOffsetHours);
        var mixedEnd = new DateTimeOffset(
            RangeYear,
            RangeMonth,
            RangeDay,
            RangeEndHour,
            EmptyTimeComponent,
            EmptyTimeComponent,
            endOffset);
        var picker = new DateTimeRangePicker { Range = new(RangeStart, mixedEnd, DateTimeRangePreset.Custom, "Mixed offset window"), ApplyRangeCommand = command };

        var applied = picker.ApplyCurrentRange();
        var appliedRange = (DateTimeRange?)command.LastParameter;

        await Assert.That(applied).IsTrue();
        await Assert.That(appliedRange?.Start?.Offset).IsEqualTo(RangeStart.Offset);
        await Assert.That(appliedRange?.End?.Offset).IsEqualTo(endOffset);
    }
}
