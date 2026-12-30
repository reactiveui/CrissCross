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

/// <summary>Checks <c>Button</c>.</summary>
public sealed partial class ButtonPropertyTests
{
    /// <summary>The amount the focus outline is drawn inside the configured thickness.</summary>
    private const double Inset = 2D;

    /// <summary>Verifies each kind of button keeps a thinner outline when the pointer leaves it while focused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PointerLeaving_AFocusedButton_KeepsTheFocusOutline()
    {
        await Assert.That(Passes()).IsTrue();

        static bool Passes()
        {
            Gen.Double[0, 10].Sample(
                static side => Holds(new ExposedCommonButton(), side, static (b, t) => b.FocusBorderThickness = t)
                    && Holds(new ExposedCommonRepeatButton(), side, static (b, t) => b.FocusBorderThickness = t)
                    && Holds(new ExposedCommonToggleButton(), side, static (b, t) => b.FocusBorderThickness = t),
                iter: 20,
                threads: 1);
            return true;
        }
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

    /// <summary>Checks the outline of one focused button.</summary>
    /// <typeparam name="T">The kind of button.</typeparam>
    /// <param name="button">The button.</param>
    /// <param name="side">The configured thickness of every edge.</param>
    /// <param name="configure">Sets the configured thickness.</param>
    /// <returns>True if the outline is the focus outline.</returns>
    private static bool Holds<T>(T button, double side, Action<T, Thickness> configure)
        where T : ButtonBase
    {
        configure(button, new(side));
        var expected = side <= Inset ? 1 : side - Inset;
        return FocusedLeave(button).BorderThickness == new Thickness(expected);
    }
}
