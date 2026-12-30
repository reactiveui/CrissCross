// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Converters;
#else
namespace CrissCross.Avalonia.UI.Converters;
#endif

/// <summary>Extracts a solid brush's color, with red as the fallback.</summary>
public class BrushToColorConverter : IValueConverter
{
    /// <summary>Gets the default instance of this converter.</summary>
    public static BrushToColorConverter Instance { get; } = new();

    /// <inheritdoc/>
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => value switch
    {
        ISolidColorBrush brush => brush.Color,
        Color color => color,
        _ => Colors.Red,
    };

    /// <inheritdoc/>
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => value is Color color ? new SolidColorBrush(color) : null;
}
