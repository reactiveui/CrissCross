// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using ProcessValueState = CrissCross.Reactive.ProcessValueState;
using ProcessValueStatus = CrissCross.Reactive.ProcessValueStatus;

namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
using ProcessValueState = CrissCross.ProcessValueState;
using ProcessValueStatus = CrissCross.ProcessValueStatus;

namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
using System.Runtime.CompilerServices;
using ProcessValueState = CrissCross.Reactive.ProcessValueState;
using ProcessValueStatus = CrissCross.Reactive.ProcessValueStatus;

namespace CrissCross.Reactive.WPF.UI.Controls;
#else
using System.Runtime.CompilerServices;
using ProcessValueState = CrissCross.ProcessValueState;
using ProcessValueStatus = CrissCross.ProcessValueStatus;

namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class ProcessValueIndicator
{
    /// <summary>Identifies the <see cref="State"/> dependency property.</summary>
    public static readonly DependencyProperty StateProperty;

    /// <summary>Identifies the <see cref="Label"/> dependency property.</summary>
    public static readonly DependencyProperty LabelProperty;

    /// <summary>Identifies the <see cref="DisplayText"/> dependency property.</summary>
    public static readonly DependencyProperty DisplayTextProperty;

    /// <summary>Identifies the <see cref="StatusText"/> dependency property.</summary>
    public static readonly DependencyProperty StatusTextProperty;

    /// <summary>Identifies the <see cref="Percentage"/> dependency property.</summary>
    public static readonly DependencyProperty PercentageProperty;

    /// <summary>Identifies the <see cref="NormalizedValue"/> dependency property.</summary>
    public static readonly DependencyProperty NormalizedValueProperty;

    /// <summary>Identifies the <see cref="HasValidValue"/> dependency property.</summary>
    public static readonly DependencyProperty HasValidValueProperty;

    /// <summary>Identifies the <see cref="IsAlarm"/> dependency property.</summary>
    public static readonly DependencyProperty IsAlarmProperty;

    /// <summary>Identifies the <see cref="Status"/> dependency property.</summary>
    public static readonly DependencyProperty StatusProperty;

    /// <summary>Gets or sets the immutable process value snapshot displayed by the indicator.</summary>
    public ProcessValueState? State
    {
        get => (ProcessValueState?)GetValue(StateProperty);
        set => SetValue(StateProperty, value);
    }

    /// <summary>Gets the measurement label projected from <see cref="State"/>.</summary>
    public string Label => (string)GetValue(LabelProperty);

    /// <summary>Gets the formatted value and unit projected from <see cref="State"/>.</summary>
    public string DisplayText => (string)GetValue(DisplayTextProperty);

    /// <summary>Gets the textual status projected from <see cref="State"/>.</summary>
    public string StatusText => (string)GetValue(StatusTextProperty);

    /// <summary>Gets the clamped range percentage projected from <see cref="State"/>.</summary>
    public double Percentage => (double)GetValue(PercentageProperty);

    /// <summary>Gets the clamped normalized range position projected from <see cref="State"/>.</summary>
    public double NormalizedValue => (double)GetValue(NormalizedValueProperty);

    /// <summary>Gets a value indicating whether <see cref="State"/> contains a displayable value.</summary>
    public bool HasValidValue => (bool)GetValue(HasValidValueProperty);

    /// <summary>Gets a value indicating whether <see cref="State"/> resolves to an alarm status.</summary>
    public bool IsAlarm => (bool)GetValue(IsAlarmProperty);

    /// <summary>Gets the semantic status projected from <see cref="State"/>.</summary>
    public ProcessValueStatus Status => (ProcessValueStatus)GetValue(StatusProperty);

    /// <summary>Copies the immutable state snapshot into template-bindable dependency properties.</summary>
    /// <param name="state">The process value state, or <see langword="null"/> for the empty fallback.</param>
    protected virtual void OnStateChanged(ProcessValueState? state) => ApplyState(state ?? CrissCross.ControlRules.ProcessValueSnapshots.Empty);
}
