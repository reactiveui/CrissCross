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

/// <summary>Checks the rules of <see cref="BrushToColorConverter"/>.</summary>
public sealed partial class BrushToColorConverterPropertyTests
{
    /// <summary>A brush gives its color, and a color stays.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_GivesTheColorOfTheBrush() =>
        await Assert.That((PropertyCheck.Holds(
                GeneratedColors.Color,
                static color =>
                {
                    var converter = new BrushToColorConverter();
                    return (Color)converter.Convert(new SolidColorBrush(color), typeof(Color), null!, string.Empty) == color
                        && (Color)converter.Convert(color, typeof(Color), null!, string.Empty) == color;
                }) > 0)).IsTrue();
}
