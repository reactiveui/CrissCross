// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CsCheck;
using PlotKeys = CrissCross.Plot.Interactivity.StandardKeys;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks how WPF input values become plot input.</summary>
public sealed class PlotInputMappingPropertyTests
{
    /// <summary>Every combination of the four WPF modifier keys.</summary>
    private const int ModifierCombinations = 15;

    /// <summary>Checks the held modifier keys replace the ones held before.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetModifierKeys_ReplacesTheHeldKeys()
    {
        var processor = new PlotControl().UserInputProcessor;
        var combinations = Gen.Int[0, ModifierCombinations].Select(static bits => (ModifierKeys)bits);
        combinations.Sample(
            mods =>
            {
                PlotInputMapping.SetModifierKeys(processor, mods);
                return processor.KeyState.IsPressed(PlotKeys.Alt) == ((mods & ModifierKeys.Alt) != 0)
                    && processor.KeyState.IsPressed(PlotKeys.Control) == ((mods & ModifierKeys.Control) != 0)
                    && processor.KeyState.IsPressed(PlotKeys.Shift) == ((mods & ModifierKeys.Shift) != 0);
            },
            threads: 1);
        PlotInputMapping.SetModifierKeys(processor, ModifierKeys.None);

        var held = processor.KeyState.IsPressed(PlotKeys.Shift);

        await Assert.That(held).IsFalse();
    }
}
