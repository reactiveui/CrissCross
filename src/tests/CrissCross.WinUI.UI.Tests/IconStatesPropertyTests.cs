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

/// <summary>Checks the rules of <c>IconStates</c>.</summary>
public sealed class IconStatesPropertyTests
{
    /// <summary>The state says whether there is an icon, and whether there is content beside it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetState_FollowsTheIconAndContent() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.String[0, 3].Null(), Drawn.Of).Sample(static (has, content) =>
        {
            var expected = IconStates.NoIcon;
            if (has)
            {
                expected = string.IsNullOrEmpty(content) ? IconStates.IconOnly : IconStates.IconAndContent;
            }

            return string.Equals(IconStates.GetState(has ? "icon" : null, content), expected, StringComparison.Ordinal);
        })).ThrowsNothing();
}
