// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using NumberBox = CrissCross.Reactive.WinUI.UI.Controls.NumberBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using NumberBox = CrissCross.WinUI.UI.Controls.NumberBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>NumberBox</c>.</summary>
public sealed partial class NumberBoxPropertyTests
{
    /// <summary>The largest value of the box.</summary>
    private const double Largest = 20D;

    /// <summary>A value is held inside the limits and announced when it changes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnValueChanged_KeepsTheValueInsideTheLimits() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Select(Gen.Int[-20, 0], Gen.Int[1, 20], Gen.Int[-40, 40], Drawn.Of),
            static (_, input) =>
            {
                var (minimum, maximum, written) = input;
                var box = new NumberBox { Minimum = minimum, Maximum = maximum };
                var announced = 0;
                box.ValueChanged += (_, _) => announced++;
                box.Value = written;
                return box.Value is { } held && DoubleComparison.AreClose(held, Math.Clamp(written, minimum, maximum)) && announced > 0;
            })).IsTrue();

    /// <summary>The spin buttons step by the small change inside the limits, and the clear button empties the box.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnTemplateButtonClickAndOnTextChanged_StepAndClearTheValue() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Select(Gen.Int[0, 20], Gen.Int[1, 5], Gen.Bool, Drawn.Of),
            static (_, input) =>
            {
                var (start, step, up) = input;
                var box = new ProbeBox { Minimum = 0D, Maximum = Largest, SmallChange = step, Value = start };
                box.Press(up ? "increment" : "decrement");
                var stepped = box.Value is { } held && DoubleComparison.AreClose(held, Math.Clamp(up ? start + step : start - step, 0D, Largest));
                box.Press("clear");
                return stepped && box.Text.Length == 0;
            })).IsTrue();

    /// <summary>Exposes the protected button handler.</summary>
    private sealed class ProbeBox : NumberBox
    {
        /// <summary>Presses a template button.</summary>
        /// <param name="parameter">The button.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Press(string parameter) => OnTemplateButtonClick(parameter);
    }
}
