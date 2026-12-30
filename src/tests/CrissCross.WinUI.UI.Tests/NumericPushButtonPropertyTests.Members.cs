// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using NumericPushButton = CrissCross.Reactive.WinUI.UI.Controls.NumericPushButton;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using NumericPushButton = CrissCross.WinUI.UI.Controls.NumericPushButton;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>NumericPushButton</c>.</summary>
public sealed partial class NumericPushButtonPropertyTests
{
    /// <summary>The limit of the button on each side of zero.</summary>
    private const double Limit = 1000D;

    /// <summary>Both observables and the single value follow the value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ValueSingleAndValueDoubleObservableAndValueSingleObservable_FollowTheValue() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Int[-1000, 1000],
            static (_, value) =>
            {
                using var button = new NumericPushButton { Minimum = -Limit, Maximum = Limit };
                var doubles = new List<double>();
                var singles = new List<float>();
                using var first = button.ValueDoubleObservable.Subscribe(change => doubles.Add(change.Value));
                using var second = button.ValueSingleObservable.Subscribe(change => singles.Add(change.Value));
                button.Value = value;
                button.DisposeKeypad();
                button.DisposeKeypad();
                return DoubleComparison.AreClose(button.ValueSingle, (float)button.Value)
                    && (doubles.Count == 0 || DoubleComparison.AreClose(doubles[^1], button.Value))
                    && (singles.Count == 0 || DoubleComparison.AreClose(singles[^1], (float)button.Value));
            })).IsTrue();

    /// <summary>A running test process is not in design mode, and disposing any number of times is harmless.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisposeAndInDesignMode_AllowRepeatedDisposal() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Int[1, 3],
            static (_, times) =>
            {
                var button = new ProbeButton();
                for (var index = 0; index < times; index++)
                {
                    button.Dispose();
                }

                return !ProbeButton.Designing;
            })).IsTrue();

    /// <summary>Exposes the protected member.</summary>
    private sealed class ProbeButton : NumericPushButton
    {
        /// <summary>Gets a value indicating whether the designer runs the code.</summary>
        internal static bool Designing => InDesignMode;
    }
}
