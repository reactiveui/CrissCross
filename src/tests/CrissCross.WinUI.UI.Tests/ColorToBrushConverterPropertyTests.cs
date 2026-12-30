// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <see cref="ColorToBrushConverter"/>.</summary>
public sealed class ColorToBrushConverterPropertyTests
{
    /// <summary>The color of the brush is the color that made it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ConvertBack_UndoesConvert() =>
        await Assert.That((PropertyCheck.Holds(
                GeneratedColors.Color,
                static color =>
                {
                    var converter = new ColorToBrushConverter();
                    var brush = (SolidColorBrush)converter.Convert(color, typeof(Brush), null!, string.Empty);
                    return brush.Color == color && (Color)converter.ConvertBack(brush, typeof(Color), null!, string.Empty) == color;
                }) > 0)).IsTrue();
}
