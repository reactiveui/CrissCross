// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;
using System.Windows;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Takes both sides of the choices in <c>NumberPad</c>.</summary>
public sealed partial class NumberPadPropertyTests
{
    /// <summary>A digit pressed before the keypad was ever shown starts the number.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DigitPress_BeforeShowing_StartsTheNumber()
    {
        const double limit = 100D;
        const double typed = 11D;
        using NumberPad pad = new(new KeypadOwner { Maximum = limit });
        var one = FindDigitOne(pad);

        one!.RaiseEvent(new(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
        one.RaiseEvent(new(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
        var shown = pad.Value.Value;
        await Assert.That(shown).IsNotNull();
        await Assert.That(Math.Abs(shown!.Value - typed) < double.Epsilon).IsTrue();
    }

    /// <summary>Finds the keypad's button for the digit one.</summary>
    /// <param name="element">Where to look.</param>
    /// <returns>The button, or null.</returns>
    private static System.Windows.Controls.Button? FindDigitOne(DependencyObject element)
    {
        if (element is System.Windows.Controls.Button { Tag: "1" } button)
        {
            return button;
        }

        foreach (var child in LogicalTreeHelper.GetChildren(element))
        {
            if (child is DependencyObject next && FindDigitOne(next) is { } found)
            {
                return found;
            }
        }

        return null;
    }
}
