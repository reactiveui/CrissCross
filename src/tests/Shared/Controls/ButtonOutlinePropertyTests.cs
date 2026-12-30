// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of <c>ButtonOutline</c>.</summary>
public sealed class ButtonOutlinePropertyTests
{
    /// <summary>How much thinner the focus edge is than the hover edge.</summary>
    private const double Inset = 2D;

    /// <summary>The widest generated edge.</summary>
    private const double Widest = 100D;

    /// <summary>Every focus edge is the hover edge thinned by two, and never below one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Focused_AnyThickness_ThinsEachEdge() =>
        await Assert.That(static () => Gen.Select(Gen.Double[0D, Widest], Gen.Double[0D, Widest], Gen.Double[0D, Widest], Gen.Double[0D, Widest], Drawn.Of).Sample(
            static (left, top, right, bottom) =>
                ButtonOutline.Focused(new(left, top, right, bottom)).Equals(new(Thin(left), Thin(top), Thin(right), Thin(bottom))))).ThrowsNothing();

    /// <summary>Thins one edge the plain way.</summary>
    /// <param name="edge">The hover thickness.</param>
    /// <returns>The focus thickness.</returns>
    private static double Thin(double edge) => edge > Inset ? edge - Inset : 1D;
}
