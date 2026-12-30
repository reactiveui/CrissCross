// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Border = Microsoft.UI.Xaml.Controls.Border;
using Button = Microsoft.UI.Xaml.Controls.Button;
using StackPanel = Microsoft.UI.Xaml.Controls.StackPanel;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Border = Microsoft.UI.Xaml.Controls.Border;
using Button = Microsoft.UI.Xaml.Controls.Button;
using StackPanel = Microsoft.UI.Xaml.Controls.StackPanel;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>CommonButtonBase</c> and its repeat and toggle twins.</summary>
public sealed partial class CommonButtonBaseTests
{
    /// <summary>A style name that no theme has.</summary>
    private const string UnknownStyle = "NoSuchButtonStyle";

    /// <summary>A button built from a style name takes the style that has it, and none otherwise.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Constructor_WithAStyleName_TakesOnlyAStyleThatExists()
    {
        var check = static () =>
        {
            var resources = Application.Current.Resources;
            var style = new Style(typeof(Microsoft.UI.Xaml.Controls.Primitives.ButtonBase));
            resources[nameof(CommonButtonBaseTests)] = style;
            try
            {
                var repeat = new StyledRepeatButton(nameof(CommonButtonBaseTests));
                var missingRepeat = new StyledRepeatButton(UnknownStyle);
                var plain = new StyledButton(nameof(CommonButtonBaseTests));
                var missingPlain = new StyledButton(UnknownStyle);
                var toggle = new StyledToggleButton(nameof(CommonButtonBaseTests));
                var missingToggle = new StyledToggleButton(UnknownStyle);
                return $"{plain.Style == style} {missingPlain.Style is null} {repeat.Style == style} {missingRepeat.Style is null} {toggle.Style == style} {missingToggle.Style is null}";
            }
            finally
            {
                _ = resources.Remove(nameof(CommonButtonBaseTests));
            }
        };
        var seen = check();

        await Assert.That(seen).IsEqualTo("True True True True True True");
    }

    /// <summary>A pressed repeat button clicks on each tick while it is enabled, and a released one does not.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task HandleTick_ClicksOnlyAPressedAndEnabledButton()
    {
        var seen = string.Empty;
        var repeat = new BezelRepeatButton { Delay = 0, Interval = 0 };
        await TestWindow.Show(repeat, () =>
        {
            var clicks = 0;
            repeat.Click += (_, _) => clicks++;

            BezelRepeatButton.HandlePressedChanged(repeat, false);
            BezelRepeatButton.HandleTick(repeat, true);
            var beforeATimer = clicks;
            BezelRepeatButton.HandlePressedChanged(repeat, true);
            BezelRepeatButton.HandlePressedChanged(repeat, true);
            BezelRepeatButton.HandleTick(repeat, true);
            var pressed = clicks;
            BezelRepeatButton.HandleTick(repeat, false);
            repeat.IsEnabled = false;
            BezelRepeatButton.HandleTick(repeat, true);
            BezelRepeatButton.HandlePressedChanged(repeat, false);
            seen = $"{beforeATimer} {pressed} {clicks}";

            return Task.CompletedTask;
        });

        await Assert.That(seen).IsEqualTo("1 2 2");
    }

    /// <summary>The indicator shows for the pointer and for the focus, and hides without both.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Indicator_FollowsThePointerAndTheFocus()
    {
        var seen = new List<string>();
        var plain = new BezelButton();
        var repeat = new BezelRepeatButton();
        var toggle = new BezelToggleButton();
        var other = new Button();
        var panel = new StackPanel();
        panel.Children.Add(other);
        panel.Children.Add(plain);
        panel.Children.Add(repeat);
        panel.Children.Add(toggle);
        await TestWindow.Show(panel, async () =>
        {
            seen.Add(await Follow(plain, other, static (button, over) => BezelButton.SetPointerOver((BezelButton)button, over)));
            seen.Add(await Follow(repeat, other, static (button, over) => BezelRepeatButton.SetPointerOver((BezelRepeatButton)button, over)));
            seen.Add(await Follow(toggle, other, static (button, over) => BezelToggleButton.SetPointerOver((BezelToggleButton)button, over)));
        });

        await Assert.That(string.Join("; ", seen)).IsEqualTo("True True True True; True True True True; True True True True");
    }

    /// <summary>Puts the pointer and the focus on a button and takes them away again.</summary>
    /// <param name="button">The button.</param>
    /// <param name="other">A button that takes the focus back.</param>
    /// <param name="setPointerOver">Tells the button where the pointer is.</param>
    /// <returns>Whether the indicator showed for the pointer, stayed hidden without it, showed for the focus and hid without it.</returns>
    private static async Task<string> Follow(Microsoft.UI.Xaml.Controls.Control button, Button other, Action<object, bool> setPointerOver)
    {
        _ = other.Focus(FocusState.Programmatic);
        _ = await TestWindow.WaitUntil(() => button.FocusState == FocusState.Unfocused);
        var indicator = FindIndicator(button)!;

        setPointerOver(button, true);
        var over = indicator.BorderThickness.Left > 0;
        setPointerOver(button, false);
        var left = indicator.BorderThickness.Left <= 0;

        _ = button.Focus(FocusState.Keyboard);
        var focused = await TestWindow.WaitUntil(() => indicator.BorderThickness.Left > 0);
        _ = other.Focus(FocusState.Programmatic);
        var unfocused = await TestWindow.WaitUntil(() => indicator.BorderThickness.Left <= 0);

        return $"{over} {left} {focused} {unfocused}";
    }

    /// <summary>Finds the focus indicator in the template of a button.</summary>
    /// <param name="root">The element to search from.</param>
    /// <returns>The indicator, or null.</returns>
    private static Border? FindIndicator(DependencyObject root)
    {
        for (var i = 0; i < Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChild(root, i);
            if (child is Border { Name: "PART_UserHintBorder" } border)
            {
                return border;
            }

            if (FindIndicator(child) is { } nested)
            {
                return nested;
            }
        }

        return null;
    }

    /// <summary>A button built from a style name.</summary>
    /// <param name="styleName">The name.</param>
    private sealed partial class StyledButton(string styleName) : CommonButtonBase(styleName);

    /// <summary>A repeat button built from a style name.</summary>
    /// <param name="styleName">The name.</param>
    private sealed partial class StyledRepeatButton(string styleName) : CommonRepeatButtonBase(styleName);

    /// <summary>A toggle button built from a style name.</summary>
    /// <param name="styleName">The name.</param>
    private sealed partial class StyledToggleButton(string styleName) : CommonToggleButtonBase(styleName);
}
