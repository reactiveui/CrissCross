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
using Size = Windows.Foundation.Size;
using TextBox = Microsoft.UI.Xaml.Controls.TextBox;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Border = Microsoft.UI.Xaml.Controls.Border;
using FontIcon = Microsoft.UI.Xaml.Controls.FontIcon;
using Grid = Microsoft.UI.Xaml.Controls.Grid;
using Image = Microsoft.UI.Xaml.Controls.Image;
using Size = Windows.Foundation.Size;
using TextBox = Microsoft.UI.Xaml.Controls.TextBox;
using Window = Microsoft.UI.Xaml.Window;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <c>SquareLayout</c>.</summary>
public sealed class SquareLayoutPropertyTests
{
    /// <summary>The two sides that share the room left over.</summary>
    private const double Halves = 2D;

    /// <summary>The square has the shorter side and sits in the middle.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Place_CentersTheShorterSide() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, 1000], Gen.Int[0, 1000], Drawn.Of).Sample(static (width, height) =>
        {
            var side = Math.Min(width, height);
            var place = SquareLayout.Place(new(width, height));
            return SquareLayout.Constrain(new(width, height)) == new Size(side, side)
                && place == new Rect((width - side) / Halves, (height - side) / Halves, side, side);
        })).ThrowsNothing();
}
