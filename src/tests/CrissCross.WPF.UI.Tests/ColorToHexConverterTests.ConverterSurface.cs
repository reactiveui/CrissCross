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

/// <summary>Checks <c>ColorToHexConverter</c>.</summary>
public sealed class ColorToHexConverterTests
{
    /// <summary>The fully opaque alpha component.</summary>
    private const byte FullAlpha = 255;

    /// <summary>The red component of the short hexadecimal color form.</summary>
    private const byte ShortHexRed = 170;

    /// <summary>The green component of the short hexadecimal color form.</summary>
    private const byte ShortHexGreen = 187;

    /// <summary>The blue component of the short hexadecimal color form.</summary>
    private const byte ShortHexBlue = 204;

    /// <summary>The alpha component of the four-digit hexadecimal color form.</summary>
    private const byte ShortHexAlpha = 17;

    /// <summary>The expected number of alpha-change events.</summary>
    private const int ExpectedAlphaChangeEventCount = 1;

    /// <summary>The zero integer used by integer converter tests.</summary>
    private const int IntegerZero = 0;

    /// <summary>Provides the color represented by the short hexadecimal form.</summary>
    private static readonly Color ShortHexColor =
        Color.FromArgb(FullAlpha, ShortHexRed, ShortHexGreen, ShortHexBlue);

    /// <summary>Provides the color represented by the alpha short hexadecimal form.</summary>
    private static readonly Color ShortHexAlphaColor =
        Color.FromArgb(ShortHexAlpha, ShortHexRed, ShortHexGreen, ShortHexBlue);

    /// <summary>Verifies hexadecimal color conversion supports short, long, alpha, and invalid forms.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HexConverters_HandleAllSupportedShapesAndInvalidValues()
    {
        var standard = new StandardConverters.ColorToHexConverter();
        var standardEventCount = IntegerZero;
        standard.OnShowAlphaChange += (_, _) => standardEventCount++;

        foreach (var converter in new IValueConverter[] { standard, })
        {
            await Assert.That(converter.Convert(null!, typeof(string), null!, CultureInfo.InvariantCulture)).IsEqualTo(DependencyProperty.UnsetValue);
            await Assert.That(converter.Convert(Colors.CornflowerBlue, typeof(string), null!, CultureInfo.InvariantCulture)).IsEqualTo("#FF6495ED");
            await Assert.That(converter.ConvertBack("#abc", typeof(Color), null!, CultureInfo.InvariantCulture)).IsEqualTo(ShortHexColor);
            await Assert.That(converter.ConvertBack("#1abc", typeof(Color), null!, CultureInfo.InvariantCulture)).IsEqualTo(ShortHexAlphaColor);
            await Assert.That(converter.ConvertBack("6495ED", typeof(Color), null!, CultureInfo.InvariantCulture)).IsEqualTo(Colors.CornflowerBlue);
            var invalidColor = converter.ConvertBack("not-a-color", typeof(Color), null!, CultureInfo.InvariantCulture);
            await Assert.That(invalidColor).IsEqualTo(DependencyProperty.UnsetValue);
            await Assert.That(converter.ConvertBack(null!, typeof(Color), null!, CultureInfo.InvariantCulture)).IsEqualTo(DependencyProperty.UnsetValue);
        }

        standard.ShowAlpha = false;
        await Assert.That(standardEventCount).IsEqualTo(ExpectedAlphaChangeEventCount);
        await Assert.That(standard.Convert(Colors.CornflowerBlue, typeof(string), null!, CultureInfo.InvariantCulture)).IsEqualTo("#6495ED");
        await Assert.That(StandardConverters.ColorToHexConverter.ConvertBackNoAlpha("#abc")).IsEqualTo(ShortHexColor);
        await Assert.That(StandardConverters.ColorToHexConverter.ConvertBackNoAlpha("#abcd")).IsEqualTo(DependencyProperty.UnsetValue);
        await Assert.That(static () => StandardConverters.ColorToHexConverter.ConvertNoAlpha(null!)).Throws<ArgumentNullException>();
    }
}
