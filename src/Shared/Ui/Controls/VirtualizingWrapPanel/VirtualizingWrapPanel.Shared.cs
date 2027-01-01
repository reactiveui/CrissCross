// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using System.Collections.Specialized;
using Microsoft.UI.Xaml.Controls;

namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
using System.Collections.Specialized;
using Microsoft.UI.Xaml.Controls;

namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Point = System.Windows.Point;
using Size = System.Windows.Size;

namespace CrissCross.Reactive.WPF.UI.Controls;
#else
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Point = System.Windows.Point;
using Size = System.Windows.Size;

namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class VirtualizingWrapPanel
{
    /// <summary>Gets or sets the spacing mode used when arranging the items. The default value is Uniform.</summary>
    public SpacingMode SpacingMode
    {
        get => (SpacingMode)GetValue(SpacingModeProperty);
        set => SetValue(SpacingModeProperty, value);
    }

    /// <summary>Gets or sets a value that specifies the orientation in which items are arranged.</summary>
    public Orientation Orientation
    {
        get => (Orientation)GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    /// <summary>
    /// Gets or sets a value that specifies the size of the items. The default value is <see cref="Size.Empty"/>.
    /// If the value is <see cref="Size.Empty"/> the size of the items gots measured by the first realized item.
    /// </summary>
    public Size ItemSize
    {
        get => (Size)GetValue(ItemSizeProperty);
        set => SetValue(ItemSizeProperty, value);
    }

    /// <summary>Gets or sets a value indicating whether gets or sets a value that specifies if the items get stretched
    /// to fill up remaining space. The default value is false.</summary>
    /// <remarks>
    /// The MaxWidth and MaxHeight properties of the ItemContainerStyle can be used to limit the stretching.
    /// In this case the use of the remaining space will be determined by the SpacingMode property.
    /// </remarks>
    public bool StretchItems
    {
        get => (bool)GetValue(StretchItemsProperty);
        set => SetValue(StretchItemsProperty, BooleanBoxes.Of(value));
    }

    /// <summary>This virtual method is called when <see cref="Orientation"/> is changed.</summary>
    protected virtual void OnOrientationChanged() =>
        MouseWheelScrollDirection =
            Orientation == Orientation.Vertical ? ScrollDirection.Vertical : ScrollDirection.Horizontal;

    /// <summary>Gets line up scroll amount.</summary>
    /// <returns>A double.</returns>
    protected virtual double GetLineUpScrollAmount() =>
        -Math.Min(ChildSize.Height * ScrollLineDeltaItem, Viewport.Height);

    /// <summary>Gets line down scroll amount.</summary>
    /// <returns>A double.</returns>
    protected virtual double GetLineDownScrollAmount() =>
        Math.Min(ChildSize.Height * ScrollLineDeltaItem, Viewport.Height);

    /// <summary>Gets line left scroll amount.</summary>
    /// <returns>A double.</returns>
    protected virtual double GetLineLeftScrollAmount() =>
        -Math.Min(ChildSize.Width * ScrollLineDeltaItem, Viewport.Width);

    /// <summary>Gets line right scroll amount.</summary>
    /// <returns>A double.</returns>
    protected virtual double GetLineRightScrollAmount() =>
        Math.Min(ChildSize.Width * ScrollLineDeltaItem, Viewport.Width);

    /// <summary>Gets mouse wheel up scroll amount.</summary>
    /// <returns>A double.</returns>
    protected virtual double GetMouseWheelUpScrollAmount() =>
        -Math.Min(ChildSize.Height * MouseWheelDeltaItem, Viewport.Height);

    /// <summary>Gets mouse wheel down scroll amount.</summary>
    /// <returns>A double.</returns>
    protected virtual double GetMouseWheelDownScrollAmount() =>
        Math.Min(ChildSize.Height * MouseWheelDeltaItem, Viewport.Height);

    /// <summary>Gets mouse wheel left scroll amount.</summary>
    /// <returns>A double.</returns>
    protected virtual double GetMouseWheelLeftScrollAmount() =>
        -Math.Min(ChildSize.Width * MouseWheelDeltaItem, Viewport.Width);

    /// <summary>Gets mouse wheel right scroll amount.</summary>
    /// <returns>A double.</returns>
    protected virtual double GetMouseWheelRightScrollAmount() =>
        Math.Min(ChildSize.Width * MouseWheelDeltaItem, Viewport.Width);

    /// <summary>Gets page up scroll amount.</summary>
    /// <returns>A double.</returns>
    protected virtual double GetPageUpScrollAmount() => -Viewport.Height;

    /// <summary>Gets page down scroll amount.</summary>
    /// <returns>A double.</returns>
    protected virtual double GetPageDownScrollAmount() => Viewport.Height;

    /// <summary>Gets page left scroll amount.</summary>
    /// <returns>A double.</returns>
    protected virtual double GetPageLeftScrollAmount() => -Viewport.Width;

    /// <summary>Gets page right scroll amount.</summary>
    /// <returns>A double.</returns>
    protected virtual double GetPageRightScrollAmount() => Viewport.Width;

    /// <summary>Gets X panel orientation.</summary>
    /// <param name="point">The point.</param>
    /// <returns>A double.</returns>
    protected double GetX(Point point) => Orientation == Orientation.Vertical ? point.X : point.Y;

    /// <summary>Gets Y panel orientation.</summary>
    /// <param name="point">The point.</param>
    /// <returns>A double.</returns>
    protected double GetY(Point point) => Orientation == Orientation.Vertical ? point.Y : point.X;

    /// <summary>Gets panel width.</summary>
    /// <param name="size">The size.</param>
    /// <returns>A double.</returns>
    protected double GetWidth(Size size) => Orientation == Orientation.Vertical ? size.Width : size.Height;

    /// <summary>Gets panel height.</summary>
    /// <param name="size">The size.</param>
    /// <returns>A double.</returns>
    protected double GetHeight(Size size) => Orientation == Orientation.Vertical ? size.Height : size.Width;

    /// <summary>Defines panel size.</summary>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <returns>A size.</returns>
    protected Size CreateSize(double width, double height) =>
        new(
            Orientation == Orientation.Horizontal ? height : width,
            Orientation == Orientation.Horizontal ? width : height);

    /// <summary>Defines panel coordinates and size.</summary>
    /// <param name="x">The x.</param>
    /// <param name="y">The y.</param>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <returns>A rect.</returns>
    protected Rect CreateRect(double x, double y, double width, double height) =>
        new(
            Orientation == Orientation.Horizontal ? y : x,
            Orientation == Orientation.Horizontal ? x : y,
            width,
            height);
}
