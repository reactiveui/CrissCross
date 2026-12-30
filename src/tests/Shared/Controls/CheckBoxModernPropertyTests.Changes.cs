// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks what follows from a change of size, symbol or command answer.</summary>
public sealed partial class CheckBoxModernPropertyTests
{
    /// <summary>Verifies the tick follows the symbol of the state the box is in.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TickText_FollowsTheSymbolOfTheState() =>
        await Assert.That(await UiProperty.Sample(
            static () => new CheckBoxModern(),
            Gen.Select(Gen.Bool, Gen.Enum<Icons>(), Gen.Enum<Icons>(), Drawn.Of),
            static (box, input) =>
            {
                var (ticked, on, off) = input;
                box.Checked = ticked;
                box.CheckedSymbol = on;
                box.UncheckedSymbol = off;
                return box.TickText == CheckBoxModern.GetIcon(ticked ? on : off);
            })).IsTrue();

    /// <summary>Verifies the text size follows the box size only while it is left to the box.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FontSize_FollowsTheBoxOnlyWhenAutomatic() =>
        await Assert.That(await UiProperty.Sample(
            static () => new CheckBoxModern(),
            Gen.Select(Gen.Bool, Gen.Int[10, 60], Gen.Int[70, 100], Drawn.Of),
            static (box, input) =>
            {
                var (automatic, first, second) = input;
                box.AutoTextFontSize = false;
                box.FontSize = first;
                box.AutoTextFontSize = automatic;
                box.BoxSize = first;
                var smaller = box.FontSize;
                box.BoxSize = second;
                var followed = automatic ? box.FontSize > smaller : Math.Abs(box.FontSize - first) < 1;
                box.AutoTextFontSize = false;
                return followed;
            })).IsTrue();
}
