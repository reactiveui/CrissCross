// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>
/// AlarmBanner is an inline notification optimized for industrial/commercial alarm messages.
/// It reuses the InfoBar visual language and supports acknowledgement and close actions.
/// </summary>
[DebuggerDisplay("{ToString(),nq}")]
public partial class AlarmBanner : System.Windows.Controls.ContentControl
{
    /// <summary>Identifies the <see cref="IsActive"/> dependency property.</summary>
    public static readonly DependencyProperty IsActiveProperty = DependencyProperty.Register(
        nameof(IsActive),
        typeof(bool),
        typeof(AlarmBanner),
        new(CrissCross.ControlRules.ControlDefaults.AlarmIsActive));

    /// <summary>Identifies the <see cref="IsClosable"/> dependency property.</summary>
    public static readonly DependencyProperty IsClosableProperty = DependencyProperty.Register(
        nameof(IsClosable),
        typeof(bool),
        typeof(AlarmBanner),
        new(true));

    /// <summary>Identifies the <see cref="Severity"/> dependency property.</summary>
    public static readonly DependencyProperty SeverityProperty = DependencyProperty.Register(
        nameof(Severity),
        typeof(InfoBarSeverity),
        typeof(AlarmBanner),
        new(InfoBarSeverity.Error));

    /// <summary>Identifies the <see cref="IsAcknowledgeVisible"/> dependency property.</summary>
    public static readonly DependencyProperty IsAcknowledgeVisibleProperty = DependencyProperty.Register(
        nameof(IsAcknowledgeVisible),
        typeof(bool),
        typeof(AlarmBanner),
        new(true));

    /// <summary>Initializes a new instance of the <see cref="AlarmBanner"/> class.</summary>
    public AlarmBanner()
    {
        SetValue(
            AcknowledgeCommandProperty,
            ReactiveCommand.Create<object>(_ => SetCurrentValue(IsActiveProperty, BooleanBoxes.Of(false))));

        SetValue(CloseCommandProperty, ReactiveCommand.Create<object>(_ => SetCurrentValue(IsActiveProperty, BooleanBoxes.Of(false))));
    }
}
