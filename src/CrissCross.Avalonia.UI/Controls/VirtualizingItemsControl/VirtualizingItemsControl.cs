// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// Represents an items control that supports virtualization of its item containers to improve performance when
/// displaying large collections.
/// </summary>
/// <remarks>VirtualizingItemsControl creates and manages item containers only for items that are visible in the
/// viewport, reducing memory usage and layout overhead. This control is useful when working with large data sets where
/// rendering all items at once would be inefficient. Virtualization behavior may depend on the panel used for layout
/// and the configuration of related properties.</remarks>
[System.Diagnostics.DebuggerDisplay("VirtualizingItemsControl: {CacheLengthUnit}")]
public class VirtualizingItemsControl : global::Avalonia.Controls.ItemsControl
{
    /// <summary>Property for <see cref="CacheLengthUnit"/>.</summary>
    public static readonly StyledProperty<bool> CacheLengthUnitProperty = AvaloniaProperty.Register<
        VirtualizingItemsControl,
        bool
    >(nameof(CacheLengthUnit), false);

    /// <summary>The cache length of one viewport on each side.</summary>
    private const double OneViewport = 1;

    /// <summary>
    /// Gets or sets a value indicating whether the cache length unit is enabled. When it is, a virtualizing stack panel
    /// also keeps one viewport of items ready before and after the visible ones, from the next scroll or resize.
    /// The default is <see langword="false"/>.
    /// </summary>
    public bool CacheLengthUnit
    {
        get => GetValue(CacheLengthUnitProperty);
        set => SetValue(CacheLengthUnitProperty, value);
    }

    /// <inheritdoc/>
    protected override Size MeasureOverride(Size availableSize)
    {
        // The first measure creates the panel, so it is set up afterwards.
        var size = base.MeasureOverride(availableSize);
        if (ItemsPanelRoot is VirtualizingStackPanel panel)
        {
            panel.CacheLength = CacheLengthUnit ? OneViewport : 0;
        }

        return size;
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        ArgumentExceptionHelper.ThrowIfNull(change);
        base.OnPropertyChanged(change);
        if (change.Property != CacheLengthUnitProperty)
        {
            return;
        }

        InvalidateMeasure();
    }
}
