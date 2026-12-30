// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CrissCross.Plot;
using CsCheck;
using Actions = CrissCross.Plot.Interactivity.UserActions;
using PlotKeys = CrissCross.Plot.Interactivity.StandardKeys;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks how WPF input values become plot input.</summary>
public sealed class PlotInputMappingPropertyTests
{
    /// <summary>A pointer position.</summary>
    private static readonly Pixel Pointer = new(1F, 1F);

    /// <summary>Checks a key maps by its name, or by the shared modifier key, also when it arrives as a system key.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToPlotKey_MapsModifiersAndNames()
    {
        Gen.Enum<Key>().Where(static key => key != Key.System).Sample(static key =>
        {
            var expected = key switch
            {
                Key.LeftCtrl or Key.RightCtrl => PlotKeys.Control,
                Key.LeftAlt or Key.RightAlt => PlotKeys.Alt,
                Key.LeftShift or Key.RightShift => PlotKeys.Shift,
                _ => new CrissCross.Plot.Interactivity.Key(key.ToString()),
            };
            return PlotInputMapping.ToPlotKey(key, Key.None) == expected
                && PlotInputMapping.ToPlotKey(Key.System, key) == expected;
        });
        await Assert.That(PlotInputMapping.ToPlotKey(Key.System, Key.RightAlt)).IsEqualTo(PlotKeys.Alt);
    }

    /// <summary>Checks only a turn away from the user scrolls up.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToMouseWheelAction_DependsOnTheSign()
    {
        Gen.Int.Sample(static delta =>
            PlotInputActions.Wheel(delta, Pointer).GetType() == (delta > 0 ? typeof(Actions.MouseWheelUp) : typeof(Actions.MouseWheelDown)));
        await Assert.That(PlotInputActions.Wheel(0, Pointer)).IsTypeOf<Actions.MouseWheelDown>();
    }
}
