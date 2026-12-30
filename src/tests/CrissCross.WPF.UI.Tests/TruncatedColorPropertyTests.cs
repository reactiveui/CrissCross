// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Media;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.UIExtensions;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.UIExtensions;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the rules of <c>TruncatedColor</c>.</summary>
public sealed class TruncatedColorPropertyTests
{
    /// <summary>Each part is its share of a byte, rounded down.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task From_RoundsDown() =>
        await Assert.That(static () => Gen.Select(Gen.Double[0, 1], Gen.Double[0, 1], Gen.Double[0, 1], Gen.Double[0, 1], Drawn.Of).Sample(static (a, r, g, b) =>
        {
            var color = TruncatedColor.From(a, new(r, g, b));
            return color.A == (byte)Math.Floor(a * byte.MaxValue) && color.R == (byte)Math.Floor(r * byte.MaxValue)
                && color.G == (byte)Math.Floor(g * byte.MaxValue) && color.B == (byte)Math.Floor(b * byte.MaxValue);
        })).ThrowsNothing();
}
