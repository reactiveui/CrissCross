// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>A base for a picker that tracks a secondary color and a hint color alongside the main color.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public partial class DualPickerControlBase : System.Windows.Controls.UserControl, IDualColorPickerHost
{
    /// <summary>Identifies the dependency property for <see cref="ColorState"/>.</summary>
    public static readonly DependencyProperty ColorStateProperty = PickerControlBase.ColorStateProperty.AddOwner(typeof(DualPickerControlBase), ColorPickers.ColorStateMetadata());

    /// <summary>Identifies the dependency property for <see cref="SelectedColor"/>.</summary>
    public static readonly DependencyProperty SelectedColorProperty = PickerControlBase.SelectedColorProperty.AddOwner(typeof(DualPickerControlBase), ColorPickers.SelectedColorMetadata());

    /// <summary>Identifies the dependency property for <see cref="Color"/>.</summary>
    public static readonly DependencyProperty ColorProperty = PickerControlBase.ColorProperty.AddOwner(typeof(DualPickerControlBase));

    /// <summary>Identifies the <see cref="ColorChanged"/> event that bubbles up the control tree.</summary>
    public static readonly RoutedEvent ColorChangedEvent = PickerControlBase.ColorChangedEvent.AddOwner(typeof(DualPickerControlBase));
}
