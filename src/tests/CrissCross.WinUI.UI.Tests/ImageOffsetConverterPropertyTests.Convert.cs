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

/// <summary>Checks what <c>ImageOffsetConverter</c> does.</summary>
public sealed partial class ImageOffsetConverterPropertyTests
{
    /// <summary>An offset moves the image down by that much.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ImageOffset_MovesDown() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ImageOffsetConverter(),
            ValidValues.Number,
            static (converter, value) => converter.Convert(value, typeof(Transform), null!, string.Empty) is TranslateTransform { X: 0D } moved
                && moved.Y.CompareTo((float)value) == 0)).IsTrue();
}
