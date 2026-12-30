// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Xml.Linq;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Border = Microsoft.UI.Xaml.Controls.Border;
using FontIcon = Microsoft.UI.Xaml.Controls.FontIcon;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using Image = Microsoft.UI.Xaml.Controls.Image;
using TextBox = Microsoft.UI.Xaml.Controls.TextBox;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Border = Microsoft.UI.Xaml.Controls.Border;
using FontIcon = Microsoft.UI.Xaml.Controls.FontIcon;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using Image = Microsoft.UI.Xaml.Controls.Image;
using TextBox = Microsoft.UI.Xaml.Controls.TextBox;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <c>IndicatorBorder</c>.</summary>
public sealed class IndicatorBorderPropertyTests
{
    /// <summary>How much thinner the focus edge is than the hover edge.</summary>
    private const int Inset = 2;

    /// <summary>The pointer shows the hover edge, focus a thinner edge of at least one unit, and nothing else any.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetThickness_FollowsPointerAndFocus() =>
        await Assert.That(await UiProperty.Sample(
            static () => 0,
            Gen.Select(Gen.Bool, Gen.Bool, Gen.Int[0, 10], Drawn.Of),
            static (_, value) =>
            {
                var (over, focused, edge) = value;
                var hover = new Thickness(edge);
                var expected = 0D;
                if (over)
                {
                    expected = edge;
                }
                else if (focused)
                {
                    expected = edge <= Inset ? 1 : edge - Inset;
                }

                return IndicatorBorder.GetThickness(over, focused, hover) == new Thickness(expected);
            })).IsTrue();
}
