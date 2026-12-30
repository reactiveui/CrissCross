// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI;
using NativeButton = Microsoft.UI.Xaml.Controls.Button;
using NativeGrid = Microsoft.UI.Xaml.Controls.Grid;
using Radius = Microsoft.UI.Xaml.CornerRadius;

#if REACTIVE_SHIM
using Display = CrissCross.Reactive.WinUI.UI.ColorDisplay;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Display = CrissCross.WinUI.UI.ColorDisplay;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the parts of a shown <c>ColorDisplay</c>.</summary>
public sealed partial class ColorDisplayPropertyTests
{
    /// <summary>A corner radius for the large swatches.</summary>
    private const double Large = 8D;

    /// <summary>The share of the corner radius that the hint swatch uses.</summary>
    private const double Half = 0.5D;

    /// <summary>After a new template the new swap button swaps the colors once, and the old one does nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_Again_FollowsOnlyTheNewSwapButton()
    {
        var display = new Display { SelectedColor = Colors.Red, SecondaryColor = Colors.Blue };
        var afterOld = default(Windows.UI.Color);
        var swapped = false;
        await TestWindow.Show(display, async () =>
        {
            var old = TestWindow.Find<NativeButton>(display, "PART_SwapButton")!;
            PartTemplates.Reapply(display);
            PartTemplates.Click(old);
            PartTemplates.Click(TestWindow.Find<NativeButton>(display, "PART_SwapButton")!);
            swapped = await TestWindow.WaitUntil(() => display.SelectedColor == Colors.Blue && display.SecondaryColor == Colors.Red);
            afterOld = display.SelectedColor;
        });

        await Assert.That(swapped).IsTrue();
        await Assert.That(afterOld).IsEqualTo(Colors.Blue);
    }

    /// <summary>The hint swatch follows a change of the corner radius with half of it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CornerRadius_Changed_RoundsTheHintSwatch()
    {
        var display = new Display();
        var shown = default(Radius);
        await TestWindow.Show(display, () =>
        {
            display.CornerRadius = new(Large);
            shown = TestWindow.Find<NativeGrid>(display, "PART_HintColor")!.CornerRadius;
        });

        await Assert.That(shown).IsEqualTo(new(Large * Half));
    }

    /// <summary>Only the left button copies the hint color to the main color.</summary>
    /// <param name="isLeftButton">Whether the left button is down.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task PressHint_Button_CopiesTheHintColorForTheLeftOne(bool isLeftButton)
    {
        var display = new Display { SelectedColor = Colors.Red, HintColor = Colors.Lime };

        var used = display.PressHint(isLeftButton);

        await Assert.That(used).IsEqualTo(isLeftButton);
        await Assert.That(display.SelectedColor).IsEqualTo(isLeftButton ? Colors.Lime : Colors.Red);
    }
}
