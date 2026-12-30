// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>
/// AlarmBanner is an inline notification optimized for industrial/commercial alarm messages.
/// It reuses the InfoBar visual language and supports acknowledgement and close actions.
/// </summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[TemplateVisualState(GroupName = "ActiveStates", Name = "Active")]
[TemplateVisualState(GroupName = "ActiveStates", Name = "Inactive")]
[TemplateVisualState(GroupName = "CloseButtonStates", Name = "Closable")]
[TemplateVisualState(GroupName = "CloseButtonStates", Name = "NotClosable")]
[TemplateVisualState(GroupName = "AcknowledgeButtonStates", Name = "AcknowledgeVisible")]
[TemplateVisualState(GroupName = "AcknowledgeButtonStates", Name = "AcknowledgeCollapsed")]
[TemplateVisualState(GroupName = "SeverityStates", Name = "Informational")]
[TemplateVisualState(GroupName = "SeverityStates", Name = "Success")]
[TemplateVisualState(GroupName = "SeverityStates", Name = "Warning")]
[TemplateVisualState(GroupName = "SeverityStates", Name = "Error")]
[WinRT.GeneratedBindableCustomProperty([nameof(AcknowledgeCommand), nameof(CloseCommand)], [])]
public partial class AlarmBanner : Microsoft.UI.Xaml.Controls.ContentControl
{
    /// <summary>Identifies the <see cref="IsActive"/> dependency property.</summary>
    public static readonly DependencyProperty IsActiveProperty = DependencyProperty.Register(
        nameof(IsActive),
        typeof(bool),
        typeof(AlarmBanner),
        new(ControlDefaults.AlarmIsActive, static (d, _) => ((AlarmBanner)d).UpdateStates()));

    /// <summary>Identifies the <see cref="IsClosable"/> dependency property.</summary>
    public static readonly DependencyProperty IsClosableProperty = DependencyProperty.Register(
        nameof(IsClosable),
        typeof(bool),
        typeof(AlarmBanner),
        new(true, static (d, _) => ((AlarmBanner)d).UpdateStates()));

    /// <summary>Identifies the <see cref="Severity"/> dependency property.</summary>
    public static readonly DependencyProperty SeverityProperty = DependencyProperty.Register(
        nameof(Severity),
        typeof(InfoBarSeverity),
        typeof(AlarmBanner),
        new(InfoBarSeverity.Error, static (d, _) => ((AlarmBanner)d).UpdateStates()));

    /// <summary>Identifies the <see cref="IsAcknowledgeVisible"/> dependency property.</summary>
    public static readonly DependencyProperty IsAcknowledgeVisibleProperty = DependencyProperty.Register(
        nameof(IsAcknowledgeVisible),
        typeof(bool),
        typeof(AlarmBanner),
        new(true, static (d, _) => ((AlarmBanner)d).UpdateStates()));

    /// <summary>Initializes a new instance of the <see cref="AlarmBanner"/> class.</summary>
    public AlarmBanner()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(AlarmBanner));
        SetValue(AcknowledgeCommandProperty, ReactiveCommand.Create<object>(_ => IsActive = false));
        SetValue(CloseCommandProperty, ReactiveCommand.Create<object>(_ => IsActive = false));
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateStates();
    }

    /// <summary>Shows whether the banner is active, which buttons it has, and the look of its severity.</summary>
    private void UpdateStates()
    {
        _ = VisualStateManager.GoToState(this, IsActive ? "Active" : "Inactive", false);
        _ = VisualStateManager.GoToState(this, IsClosable ? "Closable" : "NotClosable", false);
        _ = VisualStateManager.GoToState(this, IsAcknowledgeVisible ? "AcknowledgeVisible" : "AcknowledgeCollapsed", false);
        _ = VisualStateManager.GoToState(this, Severity.ToString(), false);
    }
}
