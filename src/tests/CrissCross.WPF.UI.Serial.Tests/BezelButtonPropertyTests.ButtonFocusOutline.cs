// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Input;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using ButtonBase = System.Windows.Controls.Primitives.ButtonBase;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>BezelButton</c>.</summary>
public sealed partial class BezelButtonPropertyTests
{
    /// <summary>Verifies a bezel button also moves its outline in when the outline is one unit wide.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FocusedBezelButton_MovesAThinOutlineIn()
    {
        var push = new BezelButton();
        var repeat = new BezelRepeatButton();
        var toggle = new BezelToggleButton();
        await Assert.That(MovesIn(push, value => push.FocusBorderThickness = value)
            && MovesIn(repeat, value => repeat.FocusBorderThickness = value)
            && MovesIn(toggle, value => toggle.FocusBorderThickness = value)).IsTrue();
    }

    /// <summary>Checks a focused button moves its outline in when the outline is thin, and not otherwise.</summary>
    /// <param name="button">The button.</param>
    /// <param name="configure">Sets the focus border thickness.</param>
    /// <returns><see langword="true"/> if the margin followed the outline.</returns>
    private static bool MovesIn(ButtonBase button, Action<Thickness> configure)
    {
        const double Thick = 5D;
        configure(new(1));
        var hint = FocusedLeave(button);
        var thin = hint.Margin == new Thickness(1);
        configure(new(Thick));
        button.RaiseEvent(ButtonHint.Mouse(Mouse.MouseLeaveEvent));
        return thin && hint.Margin == new Thickness(0);
    }

    /// <summary>Focuses a button, takes the pointer away from it and returns its indicator.</summary>
    /// <param name="button">The button.</param>
    /// <returns>The indicator.</returns>
    private static System.Windows.Controls.Border FocusedLeave(ButtonBase button)
    {
        var hint = ButtonHint.Attach(button);
        var scope = new System.Windows.Controls.Grid();
        FocusManager.SetIsFocusScope(scope, true);
        _ = scope.Children.Add(button);
        FocusManager.SetFocusedElement(scope, button);
        button.RaiseEvent(ButtonHint.Mouse(Mouse.MouseLeaveEvent));
        return hint;
    }
}
