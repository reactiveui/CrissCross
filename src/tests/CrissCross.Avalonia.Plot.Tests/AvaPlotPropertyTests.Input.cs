// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Input;
using Avalonia.Media;
using CrissCross.Plot.Interactivity;
using CsCheck;
using AvaKey = Avalonia.Input.Key;
using PlotKey = CrissCross.Plot.Interactivity.Key;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Checks how the plot control translates input, and the parts of it a window does not reach.</summary>
public sealed class AvaPlotPropertyTests
{
    /// <summary>Verifies both of each modifier key are one plot key, and every other key keeps its name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetKey_MergesLeftAndRightModifiers()
    {
        Gen.OneOf(Gen.Enum<AvaKey>(), Gen.OneOf(AvaKey.LeftAlt, AvaKey.RightAlt, AvaKey.LeftShift, AvaKey.RightShift, AvaKey.LeftCtrl, AvaKey.RightCtrl)).Sample(static key =>
        {
            var expected = key switch
            {
                AvaKey.LeftAlt or AvaKey.RightAlt => StandardKeys.Alt,
                AvaKey.LeftShift or AvaKey.RightShift => StandardKeys.Shift,
                AvaKey.LeftCtrl or AvaKey.RightCtrl => StandardKeys.Control,
                _ => new PlotKey(key.ToString()),
            };
            return key.GetKey() == expected;
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies a color name and a color convert back to the same color, and anything else is left unset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColorConverter_RoundTripsColors()
    {
        var converter = new PlotSettingsColorConverter();
        var culture = System.Globalization.CultureInfo.InvariantCulture;
        Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Gen.OneOf(string.Empty, "  ", "#zz", "#12345", "notAColor"), Drawn.Of).Sample((r, g, b, blank) =>
        {
            var color = Color.FromRgb(r, g, b);
            var text = converter.ConvertBack(color, typeof(string), null, culture) as string;
            return text is not null
                && converter.Convert(text, typeof(Color), null, culture) is Color round && round == color
                && converter.Convert(blank, typeof(Color), null, culture) is Color fallback && fallback == Colors.Gray
                && converter.Convert(text, typeof(IBrush), null, culture) is SolidColorBrush brush && brush.Color == color
                && converter.Convert(r, typeof(Color), null, culture) == AvaloniaProperty.UnsetValue
                && converter.ConvertBack(blank, typeof(string), null, culture) == global::Avalonia.Data.BindingOperations.DoNothing;
        });

        await Task.CompletedTask;
    }
}
