// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text.Json.Serialization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using CrissCross.SettingsStorage;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Storage;
#else
namespace CrissCross.Avalonia.UI.Storage;
#endif

/// <summary>Converts the Avalonia positions, sizes, lengths, corners and colors that settings hold.</summary>
internal static class AvaloniaValueConverters
{
    /// <summary>The position of the third number.</summary>
    private const int Third = 2;

    /// <summary>The position of the fourth number.</summary>
    private const int Fourth = 3;

    /// <summary>Adds the converters.</summary>
    /// <param name="converters">The converters of the serializer options.</param>
    internal static void AddTo(IList<JsonConverter> converters)
    {
        string[] position = [nameof(Point.X), nameof(Point.Y)];
        string[] size = [nameof(Size.Width), nameof(Size.Height)];
        converters.Add(new NumbersJsonConverter<Point>(position, static n => new(n[0], n[1]), static v => [v.X, v.Y]));
        converters.Add(new NumbersJsonConverter<Size>(size, static n => new(n[0], n[1]), static v => [v.Width, v.Height]));
        converters.Add(new NumbersJsonConverter<Rect>(
            [.. position, .. size],
            static n => new(n[0], n[1], n[Third], n[Fourth]),
            static v => [v.X, v.Y, v.Width, v.Height]));
        converters.Add(new NumbersJsonConverter<Thickness>(
            [nameof(Thickness.Left), nameof(Thickness.Top), nameof(Thickness.Right), nameof(Thickness.Bottom)],
            static n => new(n[0], n[1], n[Third], n[Fourth]),
            static v => [v.Left, v.Top, v.Right, v.Bottom]));
        converters.Add(new NumbersJsonConverter<CornerRadius>(
            [nameof(CornerRadius.TopLeft), nameof(CornerRadius.TopRight), nameof(CornerRadius.BottomRight), nameof(CornerRadius.BottomLeft)],
            static n => new(n[0], n[1], n[Third], n[Fourth]),
            static v => [v.TopLeft, v.TopRight, v.BottomRight, v.BottomLeft]));
        converters.Add(new NumbersJsonConverter<Color>(
            [nameof(Color.A), nameof(Color.R), nameof(Color.G), nameof(Color.B)],
            static n => new((byte)n[0], (byte)n[1], (byte)n[Third], (byte)n[Fourth]),
            static v => [v.A, v.R, v.G, v.B]));
        converters.Add(new NumbersJsonConverter<PixelPoint>(position, static n => new((int)n[0], (int)n[1]), static v => [v.X, v.Y]));
        converters.Add(new NumbersJsonConverter<PixelSize>(size, static n => new((int)n[0], (int)n[1]), static v => [v.Width, v.Height]));
        converters.Add(new NumbersJsonConverter<GridLength>(
            [nameof(GridLength.Value), nameof(GridLength.GridUnitType)],
            static n => new(n[0], (GridUnitType)(int)n[1]),
            static v => [v.Value, (int)v.GridUnitType]));
    }
}
