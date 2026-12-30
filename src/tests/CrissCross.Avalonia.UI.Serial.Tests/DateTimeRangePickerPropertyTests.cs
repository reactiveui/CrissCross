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

/// <summary>Properties of <see cref="DateTimeRangePicker"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class DateTimeRangePickerPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>Checks <c>Start</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Start_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new DateTimeRangePicker()),
            Gen.DateTimeOffset.Select(static value => (DateTimeOffset?)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Start = value;
                return EqualityComparer<DateTimeOffset?>.Default.Equals(
                    target.Start,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(DateTimeRangePicker.StartProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(DateTimeRangePicker.StartProperty.Name).IsEqualTo(nameof(DateTimeRangePicker.Start));
    }

    /// <summary>Checks <c>End</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task End_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new DateTimeRangePicker()),
            Gen.DateTimeOffset.Select(static value => (DateTimeOffset?)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.End = value;
                return EqualityComparer<DateTimeOffset?>.Default.Equals(
                    target.End,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(DateTimeRangePicker.EndProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(DateTimeRangePicker.EndProperty.Name).IsEqualTo(nameof(DateTimeRangePicker.End));
    }

    /// <summary>Checks <c>SelectedPreset</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedPreset_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new DateTimeRangePicker()),
            Gen.OneOf(Enum.GetValues<DateTimeRangePreset>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SelectedPreset = value;
                return EqualityComparer<DateTimeRangePreset>.Default.Equals(
                    target.SelectedPreset,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(DateTimeRangePicker.SelectedPresetProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(DateTimeRangePicker.SelectedPresetProperty.Name).IsEqualTo(nameof(DateTimeRangePicker.SelectedPreset));
    }

    /// <summary>Checks <c>RangeLabel</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RangeLabel_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new DateTimeRangePicker()),
            Gen.String.Null(),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.RangeLabel = value;
                return EqualityComparer<string?>.Default.Equals(
                    target.RangeLabel,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(DateTimeRangePicker.RangeLabelProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(DateTimeRangePicker.RangeLabelProperty.Name).IsEqualTo(nameof(DateTimeRangePicker.RangeLabel));
    }

    /// <summary>Checks <c>ReferenceTime</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReferenceTime_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new DateTimeRangePicker()),
            Gen.DateTimeOffset,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ReferenceTime = value;
                return EqualityComparer<DateTimeOffset>.Default.Equals(
                    target.ReferenceTime,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(DateTimeRangePicker.ReferenceTimeProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(DateTimeRangePicker.ReferenceTimeProperty.Name).IsEqualTo(nameof(DateTimeRangePicker.ReferenceTime));
    }

    /// <summary>Checks <c>RangeChangedCommand</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RangeChangedCommand_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new DateTimeRangePicker()),
            Gen.Const(static () => (ICommand)ReactiveCommand.Create(static () => { })),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.RangeChangedCommand = value;
                return EqualityComparer<ICommand?>.Default.Equals(
                    target.RangeChangedCommand,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(DateTimeRangePicker.RangeChangedCommandProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(DateTimeRangePicker.RangeChangedCommandProperty.Name).IsEqualTo(nameof(DateTimeRangePicker.RangeChangedCommand));
    }
}
