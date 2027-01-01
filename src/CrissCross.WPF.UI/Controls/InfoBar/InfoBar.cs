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
/// An <see cref="InfoBar" /> is an inline notification for essential app-
/// wide messages. The InfoBar will take up space in a layout and will not
/// cover up other content or float on top of it. It supports rich content
/// (including titles, messages, and icons) and can be configured to be
/// user-dismissable or persistent.
/// </summary>
[DebuggerDisplay("{ToString(),nq}")]
public partial class InfoBar : System.Windows.Controls.ContentControl
{
    /// <inheritdoc />
    public InfoBar() =>
        SetValue(
            TemplateButtonCommandProperty,
            ReactiveCommand.Create<object>(_ => SetCurrentValue(IsOpenProperty, BooleanBoxes.Of(false))));

    /// <summary>The default and the change callback of <see cref="IsClosable"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata IsClosableMetadata() =>
        new(true);

    /// <summary>The default and the change callback of <see cref="IsOpen"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata IsOpenMetadata() =>
        new(false);

    /// <summary>The default and the change callback of <see cref="Severity"/>.</summary>
    /// <returns>The metadata.</returns>
    private static PropertyMetadata SeverityMetadata() =>
        new(InfoBarSeverity.Informational);
}
