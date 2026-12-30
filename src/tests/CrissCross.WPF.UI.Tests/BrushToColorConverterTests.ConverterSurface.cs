// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using Binding = System.Windows.Data.Binding;
using Brush = System.Windows.Media.Brush;
using Color = System.Windows.Media.Color;
#if REACTIVELIST_REACTIVE
using StandardBackButtonVisibility = CrissCross.Reactive.WPF.UI.Controls.NavigationViewBackButtonVisible;
using StandardConverters = CrissCross.Reactive.WPF.UI.Converters;
using StandardPickerType = CrissCross.Reactive.WPF.UI.PickerType;
#else
using StandardBackButtonVisibility = CrissCross.WPF.UI.Controls.NavigationViewBackButtonVisible;
using StandardConverters = CrissCross.WPF.UI.Converters;
using StandardPickerType = CrissCross.WPF.UI.PickerType;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>BrushToColorConverter</c>.</summary>
public sealed class BrushToColorConverterTests
{
    /// <summary>The standard invalid converter input.</summary>
    private const string InvalidValue = "invalid";

    /// <summary>Verifies brush and color converters preserve color values and documented fallbacks.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BrushConverters_PreserveColorsAndUseRedFallback()
    {
        IValueConverter[] brushToColor =
        [
            new StandardConverters.BrushToColorConverter(),
        ];
        IValueConverter[] colorToBrush =
        [
            new StandardConverters.ColorToBrushConverter(),
        ];
        IValueConverter[] fallbackBrush =
        [
            new StandardConverters.FallbackBrushConverter(),
        ];
        var blueBrush = new SolidColorBrush(Colors.CornflowerBlue);

        foreach (var converter in brushToColor)
        {
            await Assert.That(converter.Convert(blueBrush, typeof(Color), null!, CultureInfo.InvariantCulture)).IsEqualTo(Colors.CornflowerBlue);
            await Assert.That(converter.Convert(Colors.Green, typeof(Color), null!, CultureInfo.InvariantCulture)).IsEqualTo(Colors.Green);
            await Assert.That(converter.Convert(InvalidValue, typeof(Color), null!, CultureInfo.InvariantCulture)).IsEqualTo(Colors.Red);
            await Assert.That(converter.ConvertBack(Colors.Red, typeof(Brush), null!, CultureInfo.InvariantCulture)).IsEqualTo(Binding.DoNothing);
        }

        foreach (var converter in colorToBrush)
        {
            var converted = (SolidColorBrush)converter.Convert(
                Colors.CornflowerBlue,
                typeof(Brush),
                null!,
                CultureInfo.InvariantCulture);
            var convertedBack = (Color)converter.ConvertBack(
                converted,
                typeof(Color),
                null!,
                CultureInfo.InvariantCulture);

            await Assert.That(converted.Color).IsEqualTo(Colors.CornflowerBlue);
            await Assert.That(convertedBack).IsEqualTo(Colors.CornflowerBlue);
        }

        foreach (var converter in fallbackBrush)
        {
            await Assert.That(converter.Convert(blueBrush, typeof(Brush), null!, CultureInfo.InvariantCulture)).IsSameReferenceAs(blueBrush);
            await Assert
                .That(((SolidColorBrush)converter.Convert(Colors.Green, typeof(Brush), null!, CultureInfo.InvariantCulture)).Color)
                .IsEqualTo(Colors.Green);
            await Assert
                .That(((SolidColorBrush)converter.Convert(InvalidValue, typeof(Brush), null!, CultureInfo.InvariantCulture)).Color)
                .IsEqualTo(Colors.Red);
            await Assert.That(converter.ConvertBack(null, typeof(Color), null, CultureInfo.InvariantCulture)).IsEqualTo(Binding.DoNothing);
        }
    }
}
