// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>
/// An <see cref="InfoBar" /> is an inline notification for essential app-
/// wide messages. The InfoBar will take up space in a layout and will not
/// cover up other content or float on top of it. It supports rich content
/// (including titles, messages, and icons) and can be configured to be
/// user-dismissable or persistent.
/// </summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[TemplateVisualState(GroupName = "OpenStates", Name = "Open")]
[TemplateVisualState(GroupName = "OpenStates", Name = "Closed")]
[TemplateVisualState(GroupName = "CloseButtonStates", Name = "Closable")]
[TemplateVisualState(GroupName = "CloseButtonStates", Name = "NotClosable")]
[TemplateVisualState(GroupName = "SeverityStates", Name = "Informational")]
[TemplateVisualState(GroupName = "SeverityStates", Name = "Success")]
[TemplateVisualState(GroupName = "SeverityStates", Name = "Warning")]
[TemplateVisualState(GroupName = "SeverityStates", Name = "Error")]
[Microsoft.UI.Xaml.Data.Bindable]
public partial class InfoBar : Microsoft.UI.Xaml.Controls.ContentControl
{
    /// <summary>Initializes a new instance of the <see cref="InfoBar"/> class.</summary>
    public InfoBar()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(InfoBar));
        SetValue(TemplateButtonCommandProperty, ReactiveCommand.Create<object>(_ => IsOpen = false));
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        UpdateStates();
    }

    /// <summary>The default and the change callback of <see cref="IsClosable"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata IsClosableMetadata() =>
        new(true, static (d, _) => ((InfoBar)d).UpdateStates());

    /// <summary>The default and the change callback of <see cref="IsOpen"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata IsOpenMetadata() =>
        new(false, static (d, _) => ((InfoBar)d).UpdateStates());

    /// <summary>The default and the change callback of <see cref="Severity"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata SeverityMetadata() =>
        new(InfoBarSeverity.Informational, static (d, _) => ((InfoBar)d).UpdateStates());

    /// <summary>Shows whether the bar is open and closable, and the look of its severity.</summary>
    private void UpdateStates()
    {
        _ = VisualStateManager.GoToState(this, IsOpen ? "Open" : "Closed", false);
        _ = VisualStateManager.GoToState(this, IsClosable ? "Closable" : "NotClosable", false);
        _ = VisualStateManager.GoToState(this, Severity.ToString(), false);
    }
}
