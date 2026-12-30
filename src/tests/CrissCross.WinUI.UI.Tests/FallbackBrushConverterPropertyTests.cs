// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <see cref="FallbackBrushConverter"/>.</summary>
public sealed partial class FallbackBrushConverterPropertyTests
{
    /// <summary>A color gives a brush of that color, and a brush stays.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_GivesABrushOfTheColor() =>
        await Assert.That((PropertyCheck.Holds(
                GeneratedColors.Color,
                static color =>
                {
                    var converter = new FallbackBrushConverter();
                    var brush = (SolidColorBrush)converter.Convert(color, typeof(Brush), null!, string.Empty);
                    return brush.Color == color && ReferenceEquals(converter.Convert(brush, typeof(Brush), null!, string.Empty), brush);
                }) > 0)).IsTrue();
}
