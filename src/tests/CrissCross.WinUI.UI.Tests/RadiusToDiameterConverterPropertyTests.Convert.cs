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

/// <summary>Checks what <c>RadiusToDiameterConverter</c> does.</summary>
public sealed partial class RadiusToDiameterConverterPropertyTests
{
    /// <summary>The widest radius that is tried.</summary>
    private const int LongestRadius = 1000;

    /// <summary>A radius is half a diameter.</summary>
    private const double Diameter = 2D;

    /// <summary>A radius gives the diameter, the width of its glass and the position of its light.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Radius_GivesTheDiameter()
    {
        var diameter = new RadiusToDiameterConverter();
        await Assert.That(() => Gen.Int[0, LongestRadius].Sample(
                value => Equals(diameter.Convert((double)value, typeof(double), null!, string.Empty), value * Diameter),
                threads: 1)).ThrowsNothing();
    }
}
