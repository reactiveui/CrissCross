// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI;
using NativeSelectorBar = Microsoft.UI.Xaml.Controls.SelectorBar;

#if REACTIVE_SHIM
using Sliders = CrissCross.Reactive.WinUI.UI.ColorSliders;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Sliders = CrissCross.WinUI.UI.ColorSliders;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the color model tabs of <c>ColorSliders</c>.</summary>
public sealed partial class ColorSlidersPropertyTests
{
    /// <summary>The name of the tabs in the template.</summary>
    private const string SelectorName = "PART_Selector";

    /// <summary>Each tab names the state of its color model, and an index without a tab shows the first one.</summary>
    /// <param name="index">The index of the tab.</param>
    /// <param name="expected">The expected state.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(-1, "Rgb")]
    [Arguments(0, "Rgb")]
    [Arguments(1, "Hsv")]
    [Arguments(2, "Hsl")]
    [Arguments(3, "Rgb")]
    public async Task GetModelState_Tab_NamesTheState(int index, string expected) =>
        await Assert.That(Sliders.GetModelState(index)).IsEqualTo(expected);

    /// <summary>The sliders follow the selected tab, also after a new template, and the old tabs no longer count.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedTab_Changed_ShowsItsSliders()
    {
        var sliders = new Sliders();
        var seen = string.Empty;
        await TestWindow.Show(sliders, () =>
        {
            var old = TestWindow.Find<NativeSelectorBar>(sliders, SelectorName)!;
            old.SelectedItem = old.Items[2];
            var first = ShownSamples.State(sliders, "Rgb", "Hsv", "Hsl");

            PartTemplates.Reapply(sliders);
            var selector = TestWindow.Find<NativeSelectorBar>(sliders, SelectorName)!;
            selector.SelectedItem = selector.Items[1];
            old.SelectedItem = old.Items[0];
            seen = $"{first} {ShownSamples.State(sliders, "Rgb", "Hsv", "Hsl")}";
        });

        await Assert.That(seen).IsEqualTo("Hsl Hsv");
    }

    /// <summary>A selector without tabs selects nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_SelectorWithoutTabs_SelectsNothing()
    {
        var sliders = new Sliders { Template = PartTemplates.Load("<SelectorBar x:Name=\"PART_Selector\" />") };
        var selected = true;

        await TestWindow.Show(sliders, () => selected = TestWindow.Find<NativeSelectorBar>(sliders, SelectorName)!.SelectedItem is not null);

        await Assert.That(selected).IsFalse();
    }

    /// <summary>A change of the color is reported to the handlers that there are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColorChanged_Subscribed_ReportsTheColor()
    {
        var sliders = new Sliders { SelectedColor = Colors.Red };
        var reported = default(Windows.UI.Color);
        sliders.ColorChanged += (_, e) => reported = e.Color;

        sliders.SelectedColor = Colors.Blue;

        await Assert.That(reported).IsEqualTo(Colors.Blue);
    }
}
