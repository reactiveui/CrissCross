// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;
using ReactiveUI;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class AlarmBanner
{
    /// <summary>Identifies the <see cref="Message"/> dependency property.</summary>
    public static readonly DependencyProperty MessageProperty = DependencyProperty.Register(
        nameof(Message),
        typeof(string),
        typeof(AlarmBanner),
        new(string.Empty));

    /// <summary>Identifies the <see cref="AcknowledgeText"/> dependency property.</summary>
    public static readonly DependencyProperty AcknowledgeTextProperty = DependencyProperty.Register(
        nameof(AcknowledgeText),
        typeof(string),
        typeof(AlarmBanner),
        new("Acknowledge"));

    /// <summary>Identifies the <see cref="AcknowledgeCommand"/> dependency property.</summary>
    public static readonly DependencyProperty AcknowledgeCommandProperty = DependencyProperty.Register(
        nameof(AcknowledgeCommand),
        typeof(IReactiveCommand),
        typeof(AlarmBanner),
        new(null));

    /// <summary>Identifies the <see cref="CloseCommand"/> dependency property.</summary>
    public static readonly DependencyProperty CloseCommandProperty = DependencyProperty.Register(
        nameof(CloseCommand),
        typeof(IReactiveCommand),
        typeof(AlarmBanner),
        new(null));

    /// <summary>Gets or sets a value indicating whether the alarm banner is active and visible.</summary>
    public bool IsActive
    {
        get => (bool)GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets a value indicating whether the user can close the banner.</summary>
    public bool IsClosable
    {
        get => (bool)GetValue(IsClosableProperty);
        set => SetValue(IsClosableProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets or sets the text message displayed by the banner.</summary>
    public string Message
    {
        get => (string)GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    /// <summary>Gets or sets the severity for the banner.</summary>
    public InfoBarSeverity Severity
    {
        get => (InfoBarSeverity)GetValue(SeverityProperty);
        set => SetValue(SeverityProperty, value);
    }

    /// <summary>Gets or sets the label for the acknowledge button.</summary>
    public string AcknowledgeText
    {
        get => (string)GetValue(AcknowledgeTextProperty);
        set => SetValue(AcknowledgeTextProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether the acknowledge button is visible.</summary>
    public bool IsAcknowledgeVisible
    {
        get => (bool)GetValue(IsAcknowledgeVisibleProperty);
        set => SetValue(IsAcknowledgeVisibleProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Gets the acknowledge command.</summary>
    public IReactiveCommand AcknowledgeCommand => (IReactiveCommand)GetValue(AcknowledgeCommandProperty);

    /// <summary>Gets the close command.</summary>
    public IReactiveCommand CloseCommand => (IReactiveCommand)GetValue(CloseCommandProperty);
}
