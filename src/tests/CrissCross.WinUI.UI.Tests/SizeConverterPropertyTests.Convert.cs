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

/// <summary>Checks what <c>SizeConverter</c> does.</summary>
public sealed partial class SizeConverterPropertyTests
{
    /// <summary>A size gives the side that the parameter names, and nothing for another name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Size_GivesTheNamedSide() =>
        await Assert.That(await UiProperty.Sample(
            static () => new SizeConverter(),
            Gen.Select(ValidValues.Length, ValidValues.Length, Gen.OneOf("Width", "Height", "Depth"), Drawn.Of),
            static (converter, input) =>
            {
                var (width, height, name) = input;
                var side = converter.Convert(new Size(width, height), typeof(double), name, string.Empty);
                var expected = name switch
                {
                    "Width" => new Size(width, height).Width,
                    "Height" => new Size(width, height).Height,
                    _ => 0D,
                };
                return Equals(side, expected);
            })).IsTrue();
}
