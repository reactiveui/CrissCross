// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Converters;
#else
using CrissCross.Avalonia.UI.Converters;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="ColorToBrushConverter"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class ColorToBrushConverterPropertyTests
{
    /// <summary>Checks a color gives a brush of it and the brush gives it back, and nothing gives nothing or transparent.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_AndBackKeepTheColor()
    {
        var culture = CultureInfo.InvariantCulture;
        Gen.UInt.Select(Color.FromUInt32).Sample(
            color =>
            {
                var brush = (SolidColorBrush)ColorToBrushConverter.Instance.Convert(color, typeof(IBrush), null, culture)!;
                return brush.Color == color && color.Equals(ColorToBrushConverter.Instance.ConvertBack(brush, typeof(Color), null, culture));
            },
            threads: 1);

        await Assert.That(ColorToBrushConverter.Instance.Convert(null, typeof(IBrush), null, culture)).IsNull();
        await Assert.That(ColorToBrushConverter.Instance.ConvertBack(null, typeof(Color), null, culture)).IsEqualTo(Colors.Transparent);
    }
}
