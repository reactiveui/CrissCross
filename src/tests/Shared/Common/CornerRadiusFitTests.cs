// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using Microsoft.UI.Xaml;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using Microsoft.UI.Xaml;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks how <c>CornerRadiusFit</c> scales corner radii.</summary>
public sealed class CornerRadiusFitTests
{
    /// <summary>All radii shrink by the same factor when two corners on any edge overlap.</summary>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <param name="factor">The expected factor.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(100D, 100D, 1D)]
    [Arguments(24D, 100D, 1D)]
    [Arguments(12D, 100D, 0.5D)]
    [Arguments(100D, 9D, 0.5D)]
    [Arguments(12D, 9D, 0.5D)]
    [Arguments(6D, 9D, 0.25D)]
    [Arguments(0D, 100D, 0D)]
    public async Task Fit_KeepsTheProportions(double width, double height, double factor)
    {
        const double topLeft = 8D;
        const double topRight = 4D;
        const double bottomRight = 14D;
        const double bottomLeft = 10D;

        var fitted = CornerRadiusFit.Fit(new(topLeft, topRight, bottomRight, bottomLeft), width, height);

        await Assert.That(fitted).IsEqualTo(new(topLeft * factor, topRight * factor, bottomRight * factor, bottomLeft * factor));
    }

    /// <summary>Whatever the radii and the size, the two corners of every edge fit it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Fit_AnyRadii_FitsEveryEdge()
    {
        const double largest = 500D;
        var size = Gen.Double[0D, largest];
        Gen.Select(size, size, size, size, size, size, Drawn.Of).Sample(static (topLeft, topRight, bottomRight, bottomLeft, width, height) =>
        {
            const double slack = 1E-9;
            var fitted = CornerRadiusFit.Fit(new(topLeft, topRight, bottomRight, bottomLeft), width, height);
            return fitted.TopLeft + fitted.TopRight <= width + slack
                && fitted.BottomLeft + fitted.BottomRight <= width + slack
                && fitted.TopLeft + fitted.BottomLeft <= height + slack
                && fitted.TopRight + fitted.BottomRight <= height + slack;
        });

        await Task.CompletedTask;
    }
}
