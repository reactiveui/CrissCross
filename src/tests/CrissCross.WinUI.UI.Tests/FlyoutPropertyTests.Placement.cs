// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls.Primitives;
#if REACTIVE_SHIM
using Flyout = CrissCross.Reactive.WinUI.UI.Controls.Flyout;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Flyout = CrissCross.WinUI.UI.Controls.Flyout;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the placement and the popup of a <c>Flyout</c>.</summary>
public sealed partial class FlyoutPropertyTests
{
    /// <summary>A number that names no placement.</summary>
    private const PlacementMode Unknown = (PlacementMode)99;

    /// <summary>A negative number, which names no placement either.</summary>
    private const PlacementMode Negative = (PlacementMode)(-1);

    /// <summary>A placement that the flyout does not know lets the popup choose.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetPopupPlacement_UnknownPlacement_IsAutomatic()
    {
        await Assert.That(Flyout.GetPopupPlacement(Unknown)).IsEqualTo(PopupPlacementMode.Auto);
        await Assert.That(Flyout.GetPopupPlacement(Negative)).IsEqualTo(PopupPlacementMode.Auto);
    }

    /// <summary>A flyout whose template changes follows the new popup only.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_NewTemplate_FollowsTheNewPopup()
    {
        const string Part = "<Popup x:Name=\"PART_Popup\"><Border Width=\"20\" Height=\"20\"/></Popup>";
        var flyout = new Flyout { Template = InlineTemplate.Of(Part) };
        var opened = 0;
        flyout.Opened += (_, _) => opened++;
        var seen = string.Empty;

        await TestWindow.Show(flyout, async () =>
        {
            var first = TestWindow.Find<Popup>(flyout, "PART_Popup")!;
            flyout.Template = InlineTemplate.Of(Part);
            _ = flyout.ApplyTemplate();
            flyout.UpdateLayout();
            var second = TestWindow.Find<Popup>(flyout, "PART_Popup")!;
            flyout.Show();
            _ = await TestWindow.WaitUntil(() => opened == 1);
            seen = $"{ReferenceEquals(first, second)} {first.IsOpen} {second.IsOpen} {opened}";
            flyout.Hide();
        });

        await Assert.That(seen).IsEqualTo("False False True 1");
    }
}
