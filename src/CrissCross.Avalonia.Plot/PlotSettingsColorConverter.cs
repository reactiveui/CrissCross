// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Avalonia;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#else
namespace CrissCross.Avalonia.Plot;
#endif

/// <summary>Converts plot color strings and picker colors without changing channel order.</summary>
internal sealed class PlotSettingsColorConverter : IValueConverter
{
    /// <inheritdoc />
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not string colorName)
        {
            return AvaloniaProperty.UnsetValue;
        }

        var color = ColorNames.Resolve(colorName);
        var picked = Color.FromArgb(color.A, color.R, color.G, color.B);
        return typeof(IBrush).IsAssignableFrom(targetType) ? new SolidColorBrush(picked) : picked;
    }

    /// <inheritdoc />
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is Color color ? new CrissCross.Plot.Color(color.R, color.G, color.B, color.A).ToHex() : BindingOperations.DoNothing;
}
