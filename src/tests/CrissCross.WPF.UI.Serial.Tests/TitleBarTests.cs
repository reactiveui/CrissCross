// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using Point = System.Windows.Point;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Examples of the title bar's system menu position.</summary>
public sealed class TitleBarTests
{
    /// <summary>A screen position is divided by the display scale.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SystemMenuPoint_RemovesTheDisplayScale()
    {
        const double Across = 300;
        const double Down = 150;
        const double AcrossScale = 1.5;
        const double DownScale = 1.25;
        Point expected = new(Across / AcrossScale, Down / DownScale);
        await Assert.That(TitleBar.SystemMenuPoint(new(Across, Down), new(AcrossScale, DownScale))).IsEqualTo(expected);
    }
}
