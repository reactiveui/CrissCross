// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using CrissCross.ControlRules;
using Microsoft.UI.Xaml.Controls;
using NativeTextBlock = Microsoft.UI.Xaml.Controls.TextBlock;
using SystemTimeProvider = System.TimeProvider;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Selects a range of dates and times for reports, logs, and dashboard filters.</summary>
[TemplatePart(Name = RangeTextPart, Type = typeof(NativeTextBlock))]
[TemplatePart(Name = ValidationTextPart, Type = typeof(NativeTextBlock))]
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[WinRT.GeneratedBindableCustomProperty([nameof(ApplyPresetCommand)], [])]
public partial class DateTimeRangePicker : Control
{
    /// <summary>Property for <see cref="Start"/>.</summary>
    public static readonly DependencyProperty StartProperty = DependencyProperty.Register(
        nameof(Start),
        typeof(DateTimeOffset?),
        typeof(DateTimeRangePicker),
        new(null, OnRangeEndChanged));

    /// <summary>Property for <see cref="End"/>.</summary>
    public static readonly DependencyProperty EndProperty = DependencyProperty.Register(
        nameof(End),
        typeof(DateTimeOffset?),
        typeof(DateTimeRangePicker),
        new(null, OnRangeEndChanged));

    /// <summary>Property for <see cref="CurrentRange"/>.</summary>
    public static readonly DependencyProperty CurrentRangeProperty = DependencyProperty.Register(
        nameof(CurrentRange),
        typeof(DateTimeRange),
        typeof(DateTimeRangePicker),
        new(null, static (d, _) => ((DateTimeRangePicker)d).ShowRange()));

    /// <summary>The name of the range text in the template.</summary>
    private const string RangeTextPart = "PART_RangeText";

    /// <summary>The name of the validation text in the template.</summary>
    private const string ValidationTextPart = "PART_ValidationText";

    /// <summary>The values that change.</summary>
    private DateTimeRangePickerState _state;

    /// <summary>Initializes a new instance of the <see cref="DateTimeRangePicker"/> class.</summary>
    public DateTimeRangePicker()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(DateTimeRangePicker));
        ApplyRangeCommand = new AlwaysAvailableCommand(_ => ApplyRange());
        ApplyPresetCommand = new AlwaysAvailableCommand(ApplyPreset);
        CurrentRange = CreateRange();
    }

    /// <summary>Fills the inputs from a preset, publishes the range and runs the change command if enabled.</summary>
    /// <param name="preset">A preset enum value or name. Names ignore case. Unrecognized input uses the custom definition.</param>
    public void ApplyPreset(object? preset)
    {
        var choice = DateRangePresets.Choose(preset, ResolveReferenceTime());

        SelectedPreset = choice.Preset;
        RangeLabel = choice.DisplayName;
        Start = choice.Range.Start;
        End = choice.Range.End;
        EmitRange(choice.Range);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _state = _state with
        {
            RangeText = GetTemplateChild(RangeTextPart) as NativeTextBlock,
            ValidationText = GetTemplateChild(ValidationTextPart) as NativeTextBlock,
        };
        ShowRange();
    }

    /// <summary>Refreshes the range snapshot without running the change command.</summary>
    /// <param name="dependencyObject">The picker whose range input changed.</param>
    /// <param name="args">The property change data.</param>
    private static void OnRangeInputChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
    {
        var picker = (DateTimeRangePicker)dependencyObject;
        picker.CurrentRange = picker.CreateRange();
    }

    /// <summary>Shows the range and what is wrong with it.</summary>
    private void ShowRange()
    {
        _state.RangeText?.Text = CurrentRange?.DisplayText ?? string.Empty;
        _state.ValidationText?.Text = CurrentRange?.ValidationMessage ?? string.Empty;
    }
}
