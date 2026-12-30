// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Border = Microsoft.UI.Xaml.Controls.Border;
using StackPanel = Microsoft.UI.Xaml.Controls.StackPanel;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Border = Microsoft.UI.Xaml.Controls.Border;
using StackPanel = Microsoft.UI.Xaml.Controls.StackPanel;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the buttons that apps derive from, and the repeat timers.</summary>
public sealed partial class CommonButtonBaseTests
{
    /// <summary>A delay that a test never sees pass.</summary>
    private const int LongDelay = 600_000;

    /// <summary>The template part that shows the outline.</summary>
    private const string IndicatorPart = "<Border x:Name=\"PART_UserHintBorder\"/>";

    /// <summary>A derived button shows its outline for the pointer, also when the pointer came before the template.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SetPointerOver_DerivedButtonsWithAnOutline_ShowIt()
    {
        var plain = new StyledButton(UnknownStyle) { Template = InlineTemplate.Of(IndicatorPart) };
        var toggle = new StyledToggleButton(UnknownStyle) { Template = InlineTemplate.Of(IndicatorPart) };
        CommonButtonBase.SetPointerOver(plain, false);
        CommonToggleButtonBase.SetPointerOver(toggle, false);
        var panel = new StackPanel();
        panel.Children.Add(plain);
        panel.Children.Add(toggle);
        var seen = string.Empty;

        await TestWindow.Show(panel, () =>
        {
            var first = TestWindow.Find<Border>(plain, "PART_UserHintBorder")!;
            var second = TestWindow.Find<Border>(toggle, "PART_UserHintBorder")!;
            CommonButtonBase.SetPointerOver(plain, true);
            CommonToggleButtonBase.SetPointerOver(toggle, true);
            var over = $"{first.BorderThickness == plain.FocusBorderThickness} {second.BorderThickness == toggle.FocusBorderThickness}";
            CommonButtonBase.SetPointerOver(plain, false);
            CommonToggleButtonBase.SetPointerOver(toggle, false);
            var toggleLeft = second.BorderThickness.Left <= 0 || toggle.FocusState != FocusState.Unfocused;
            var plainLeft = first.BorderThickness != plain.FocusBorderThickness || plain.FocusState != FocusState.Unfocused;
            seen = $"{over} {plainLeft} {toggleLeft}";
        });

        await Assert.That(seen).IsEqualTo("True True True True");
    }

    /// <summary>A repeat timer that finds its button released stops without a click.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task HandlePressedChanged_ButtonNoLongerPressed_TheTimerStopsItself()
    {
        var common = new StyledRepeatButton(UnknownStyle) { Delay = 0 };
        var gel = new GelRepeatButton { Delay = 0 };
        var bezel = new BezelRepeatButton { Delay = 0 };
        var clicks = 0;
        common.Click += (_, _) => clicks++;
        gel.Click += (_, _) => clicks++;
        bezel.Click += (_, _) => clicks++;

        CommonRepeatButtonBase.HandlePressedChanged(common, true);
        GelRepeatButton.HandlePressedChanged(gel, true);
        BezelRepeatButton.HandlePressedChanged(bezel, true);
        var started = $"{common.RepeatTimer!.IsEnabled} {gel.RepeatTimer!.IsEnabled} {bezel.RepeatTimer!.IsEnabled}";
        var stopped = await TestWindow.WaitUntil(() => !common.RepeatTimer.IsEnabled && !gel.RepeatTimer.IsEnabled && !bezel.RepeatTimer.IsEnabled);

        await Assert.That($"{started} {stopped} {clicks}").IsEqualTo("True True True True 0");
    }

    /// <summary>A direct tick of a released button stops the timer.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task HandleTick_ReleasedButton_StopsTheTimer()
    {
        var common = new StyledRepeatButton(UnknownStyle) { Delay = LongDelay };
        var gel = new GelRepeatButton { Delay = LongDelay };
        CommonRepeatButtonBase.HandlePressedChanged(common, true);
        GelRepeatButton.HandlePressedChanged(gel, true);

        CommonRepeatButtonBase.HandleTick(common, false);
        GelRepeatButton.HandleTick(gel, false);

        await Assert.That($"{common.RepeatTimer!.IsEnabled} {gel.RepeatTimer!.IsEnabled}").IsEqualTo("False False");
    }

    /// <summary>A button that leaves the window while pressed stops repeating.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Unloaded_PressedButtons_StopRepeating()
    {
        var common = new StyledRepeatButton(UnknownStyle) { Delay = LongDelay };
        var gel = new GelRepeatButton { Delay = LongDelay };
        var panel = new StackPanel();
        panel.Children.Add(common);
        panel.Children.Add(gel);
        var seen = false;

        await TestWindow.Show(panel, async () =>
        {
            CommonRepeatButtonBase.HandlePressedChanged(common, true);
            GelRepeatButton.HandlePressedChanged(gel, true);
            panel.Children.Clear();
            seen = await TestWindow.WaitUntil(() => !common.RepeatTimer!.IsEnabled && !gel.RepeatTimer!.IsEnabled);
        });

        await Assert.That(seen).IsTrue();
    }
}
