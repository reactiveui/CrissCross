// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.Gauges.Converters;
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls.Gauges.Converters;
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what <c>GlassEffectWidthConverter</c> does.</summary>
public sealed partial class GlassEffectWidthConverterPropertyTests
{
    /// <summary>A diameter gives a glass of a fixed share of twice its width.</summary>
    private const double GlassShare = 1.88D;

    /// <summary>The share of a diameter that rounding may move the width by.</summary>
    private const double Rounding = 1E-12D;

    /// <summary>A diameter gives the width of its glass.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Glass_IsAShareOfTheDiameter() =>
        await Assert.That(await UiProperty.Sample(
            static () => new GlassEffectWidthConverter(),
            ValidValues.Length,
            static (converter, value) => converter.Convert(value, typeof(double), null!, string.Empty) is double width
                && Math.Abs(width - (value * GlassShare)) <= value * Rounding)).IsTrue();
}
