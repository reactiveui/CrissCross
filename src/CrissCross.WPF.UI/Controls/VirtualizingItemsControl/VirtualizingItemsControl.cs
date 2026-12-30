// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Drawing;
using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Virtualized ItemsControl.</summary>
[ToolboxItem(true)]
[ToolboxBitmap(typeof(VirtualizingItemsControl), "VirtualizingItemsControl.bmp")]
[DebuggerDisplay("{ToString(),nq}")]
public partial class VirtualizingItemsControl : ItemsControl
{
    /// <summary>Property for <see cref="CacheLengthUnit"/>.</summary>
    public static readonly DependencyProperty CacheLengthUnitProperty = DependencyProperty.Register(
        nameof(CacheLengthUnit),
        typeof(VirtualizationCacheLengthUnit),
        typeof(VirtualizingItemsControl),
        new FrameworkPropertyMetadata(VirtualizationCacheLengthUnit.Page, OnCacheLengthUnitChanged));

    /// <summary>Gets or sets the cache length unit.</summary>
    public VirtualizationCacheLengthUnit CacheLengthUnit
    {
        get => (VirtualizationCacheLengthUnit)GetValue(CacheLengthUnitProperty);
        set => SetValue(CacheLengthUnitProperty, value);
    }

    /// <summary>Passes the unit on to the virtualizing panel setting, however the property was set.</summary>
    /// <param name="d">The control.</param>
    /// <param name="e">The change.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void OnCacheLengthUnitChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        VirtualizingPanel.SetCacheLengthUnit(d, (VirtualizationCacheLengthUnit)e.NewValue);
}
