// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Extensions;
using Microsoft.UI.Xaml;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Extensions;
using Microsoft.UI.Xaml;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Extensions;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Extensions;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the rules of <c>CornerRadiusFit</c>.</summary>
public sealed class CornerRadiusFitPropertyTests
{
    /// <summary>How far past a side rounding may leave two corners.</summary>
    private const double Tolerance = 1e-9;

    /// <summary>The fitted corners never overlap along a side, and corners that fit are left alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Fit_KeepsCornersInsideTheSides() =>
        await Assert.That(static () =>
        {
            var radius = Gen.Int[0, 50];
            Gen.Select(radius, radius, radius, radius, Gen.Int[0, 120], Gen.Int[0, 120], Drawn.Of).Sample(static (a, b, c, d, width, height) =>
            {
                var fitted = CornerRadiusFit.Fit(new(a, b, c, d), width, height);
                var fits = a + b <= width && c + d <= width && a + d <= height && b + c <= height;
                return fitted.TopLeft + fitted.TopRight <= width + Tolerance
                    && fitted.BottomLeft + fitted.BottomRight <= width + Tolerance
                    && fitted.TopLeft + fitted.BottomLeft <= height + Tolerance
                    && fitted.TopRight + fitted.BottomRight <= height + Tolerance
                    && (!fits || fitted == new CornerRadius(a, b, c, d));
            });
        }).ThrowsNothing();
}
