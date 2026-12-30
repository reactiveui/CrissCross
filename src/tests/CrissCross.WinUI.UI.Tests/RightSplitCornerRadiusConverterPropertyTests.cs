// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <see cref="RightSplitCornerRadiusConverter"/>.</summary>
public sealed partial class RightSplitCornerRadiusConverterPropertyTests
{
    /// <summary>Generates the size of one side.</summary>
    private static readonly Gen<double> Sides = ValidValues.Length;

    /// <summary>Only the corners on the right side, and the outer ones, are kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_KeepsOneSide() =>
        await Assert.That((PropertyCheck.Holds(
                Gen.Select(Sides, Sides, Sides, Sides, Drawn.Of),
                static input =>
                {
                    var (a, b, c, d) = input;
                    var result = (CornerRadius)new RightSplitCornerRadiusConverter().Convert(new CornerRadius(a, b, c, d), typeof(CornerRadius), null!, string.Empty);
                    return result.Equals(new(0, b, c, 0));
                }) > 0)).IsTrue();
}
