// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using Windows.UI;
using Size = Windows.Foundation.Size;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.Gauges.Converters;
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.Gauges.Converters;
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what <c>ColorToSolidColorBrushConverter</c> does.</summary>
public sealed partial class ColorToSolidColorBrushConverterPropertyTests
{
    /// <summary>A color gives a solid brush of that color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Color_GivesASolidBrush() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ColorToSolidColorBrushConverter(),
            UiValues.AnyColor,
            static (converter, color) => converter.Convert(color, typeof(Brush), null!, string.Empty) is SolidColorBrush brush
                && brush.Color.Equals(color))).IsTrue();
}
