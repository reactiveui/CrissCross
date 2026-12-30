// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using Border = System.Windows.Controls.Border;
using ButtonBase = System.Windows.Controls.Primitives.ButtonBase;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>BezelButton</c>.</summary>
public sealed partial class BezelButtonPropertyTests
{
    /// <summary>The alpha of the shade over a disabled button.</summary>
    private const byte ShadeAlpha = 0x55;

    /// <summary>Verifies each styled button shades its outline border while disabled and hides the outline on load.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ThemeTemplate_ShadesAndOutlinesEachButton()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Func<ButtonBase>[] buttons =
            [
                static () => new BezelButton(),
                static () => new BezelRepeatButton(),
                static () => new BezelToggleButton(),
                static () => new GelButton(),
                static () => new GelRepeatButton(),
                static () => new GelToggleButton(),
            ];

            Gen.Select(Gen.Int[0, buttons.Length - 1], Gen.Bool, Drawn.Of<int, bool>).Sample(
                input => FollowsItsState(buttons[input.First](), input.Second),
                iter: 24,
                threads: 1);
            return true;
        }
    }

    /// <summary>Styles one button from the library and drives its enabled and loaded states.</summary>
    /// <param name="button">The button.</param>
    /// <param name="disabledBeforeTemplate">Whether the button is disabled before it has a template.</param>
    /// <returns>True when the outline border follows the state.</returns>
    private static bool FollowsItsState(ButtonBase button, bool disabledBeforeTemplate)
    {
        button.IsEnabled = !disabledBeforeTemplate;
        button.Style = ExposedCommonButton.ExposedControlStyle(button.GetType().Name);
        _ = button.ApplyTemplate();
        if (button.Template.FindName("PART_UserHintBorder", button) is not Border hint)
        {
            return false;
        }

        button.RaiseEvent(new(FrameworkElement.LoadedEvent));
        var loaded = hint.BorderThickness == new Thickness(0) && IsShaded(hint) == disabledBeforeTemplate;

        button.IsEnabled = false;
        var disabled = IsShaded(hint);
        button.IsEnabled = true;

        return loaded && disabled && hint.Background is null;
    }

    /// <summary>Tells whether the border carries the disabled shade.</summary>
    /// <param name="hint">The border.</param>
    /// <returns>True when it does.</returns>
    private static bool IsShaded(Border hint) => hint.Background is SolidColorBrush { Color.A: ShadeAlpha };
}
