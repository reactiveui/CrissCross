// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text.Json.Serialization;
using CrissCross.SettingsStorage;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using Windows.Foundation;

namespace CrissCross.Reactive.WinUI.UI.Storage;
#elif CRISSCROSS_WINUI
using Windows.Foundation;

namespace CrissCross.WinUI.UI.Storage;
#elif REACTIVELIST_REACTIVE
using Point = System.Windows.Point;
using Size = System.Windows.Size;

namespace CrissCross.Reactive.WPF.UI.Storage;
#else
using Point = System.Windows.Point;
using Size = System.Windows.Size;

namespace CrissCross.WPF.UI.Storage;
#endif

/// <summary>Reads and writes the positions, sizes and edges that WPF and WinUI have in common.</summary>
internal static class LayoutValueConverters
{
    /// <summary>The position of the third number of a value.</summary>
    private const int Third = 2;

    /// <summary>The position of the fourth number of a value.</summary>
    private const int Fourth = 3;

    /// <summary>Adds the converters to the settings of a serializer.</summary>
    /// <param name="converters">The converters of the serializer.</param>
    internal static void AddTo(IList<JsonConverter> converters)
    {
        string[] position = [nameof(Point.X), nameof(Point.Y)];
        string[] size = [nameof(Size.Width), nameof(Size.Height)];
        converters.Add(new NumbersJsonConverter<Point>(position, static n => new(n[0], n[1]), static v => [v.X, v.Y]));

        // The constructors refuse the negative infinities that the empty size and rectangle are made of.
        converters.Add(new NumbersJsonConverter<Size>(
            size,
            static n => double.IsNegativeInfinity(n[0]) ? Size.Empty : new(n[0], n[1]),
            static v => [v.Width, v.Height]));
        converters.Add(new NumbersJsonConverter<Rect>(
            [.. position, .. size],
            static n => double.IsNegativeInfinity(n[Third]) ? Rect.Empty : new(n[0], n[1], n[Third], n[Fourth]),
            static v => [v.X, v.Y, v.Width, v.Height]));
        converters.Add(new NumbersJsonConverter<Thickness>(
            [nameof(Thickness.Left), nameof(Thickness.Top), nameof(Thickness.Right), nameof(Thickness.Bottom)],
            static n => new(n[0], n[1], n[Third], n[Fourth]),
            static v => [v.Left, v.Top, v.Right, v.Bottom]));
        converters.Add(new NumbersJsonConverter<CornerRadius>(
            [nameof(CornerRadius.TopLeft), nameof(CornerRadius.TopRight), nameof(CornerRadius.BottomRight), nameof(CornerRadius.BottomLeft)],
            static n => new(n[0], n[1], n[Third], n[Fourth]),
            static v => [v.TopLeft, v.TopRight, v.BottomRight, v.BottomLeft]));
        converters.Add(new NumbersJsonConverter<GridLength>(
            [nameof(GridLength.Value), nameof(GridLength.GridUnitType)],
            static n => new(n[0], (GridUnitType)(int)n[1]),
            static v => [v.Value, (int)v.GridUnitType]));
    }
}
