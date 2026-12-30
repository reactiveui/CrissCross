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

/// <summary>Checks the rules of <c>IconPlacementStates</c>.</summary>
public sealed class IconPlacementStatesPropertyTests
{
    /// <summary>No icon collapses it, and an icon sits on the right only when placed there.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetState_FollowsTheIconAndItsPlace() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Enum<ElementPlacement>(), Drawn.Of).Sample(static (has, placement) =>
        {
            var expected = IconPlacementStates.None;
            if (has)
            {
                expected = placement == ElementPlacement.Right ? IconPlacementStates.Right : IconPlacementStates.Left;
            }

            return string.Equals(IconPlacementStates.GetState(has ? "icon" : null, placement), expected, StringComparison.Ordinal);
        })).ThrowsNothing();
}
