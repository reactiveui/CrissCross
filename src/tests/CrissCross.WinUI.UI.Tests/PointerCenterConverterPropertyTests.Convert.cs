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

/// <summary>Checks what <c>PointerCenterConverter</c> does.</summary>
public sealed partial class PointerCenterConverterPropertyTests
{
    /// <summary>A radius is half a diameter.</summary>
    private const double Diameter = 2D;

    /// <summary>The centre of a pointer moves it right by half of its width.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PointerCenter_MovesRightByHalf() =>
        await Assert.That(await UiProperty.Sample(
            static () => new PointerCenterConverter(),
            ValidValues.Number,
            static (converter, value) => converter.Convert(value, typeof(Transform), null!, string.Empty) is TransformGroup { Children: [RotateTransform, TranslateTransform moved] }
                && moved.X.CompareTo((float)(value / Diameter)) == 0)).IsTrue();
}
