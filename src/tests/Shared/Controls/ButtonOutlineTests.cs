// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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

/// <summary>Checks the focus outline that <c>ButtonOutline</c> calculates.</summary>
public sealed class ButtonOutlineTests
{
    /// <summary>Each focus edge is two thinner than the hover edge, and never below one.</summary>
    /// <param name="hover">The hover thickness of every edge.</param>
    /// <param name="expected">The focus thickness of every edge.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(0D, 1D)]
    [Arguments(2D, 1D)]
    [Arguments(3D, 1D)]
    [Arguments(5D, 3D)]
    public async Task Focused_ThinsTheEdges(double hover, double expected) =>
        await Assert.That(ButtonOutline.Focused(new(hover, hover, hover, hover))).IsEqualTo(new(expected, expected, expected, expected));
}
