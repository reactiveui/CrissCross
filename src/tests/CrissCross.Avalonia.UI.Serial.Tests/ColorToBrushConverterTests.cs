// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Converters;
#else
using CrissCross.Avalonia.UI.Converters;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the converter from a color to a brush.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class ColorToBrushConverterTests
{
    /// <summary>Checks a color gives a brush, and the brush gives the color back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_AndBack()
    {
        var converter = new ColorToBrushConverter();
        var brush = new SolidColorBrush(Colors.CornflowerBlue);

        await Assert.That(converter.Convert(Colors.CornflowerBlue, typeof(IBrush), null, CultureInfo.InvariantCulture)).IsTypeOf<SolidColorBrush>();
        await Assert.That(converter.ConvertBack(brush, typeof(Color), null, CultureInfo.InvariantCulture)).IsEqualTo(Colors.CornflowerBlue);
    }
}
