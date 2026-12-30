// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI
using Control = Microsoft.UI.Xaml.Controls.Control;
#else
using Control = System.Windows.Controls.Control;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Represents a themed alarm list surface.</summary>
[DebuggerDisplay("{ToString(),nq}")]
#if CRISSCROSS_WINUI
public partial class Alarms : Control
#else
public class Alarms : Control
#endif
{
    /// <summary>Identifies the <see cref="AlarmItems"/> dependency property.</summary>
    public static readonly DependencyProperty AlarmItemsProperty = DependencyProperty.Register(
        nameof(AlarmItems),
        typeof(object),
        typeof(Alarms),
        new(null));

    /// <summary>Gets or sets the alarm items collection.</summary>
    public object? AlarmItems
    {
        get => GetValue(AlarmItemsProperty);
        set => SetValue(AlarmItemsProperty, value);
    }
}
