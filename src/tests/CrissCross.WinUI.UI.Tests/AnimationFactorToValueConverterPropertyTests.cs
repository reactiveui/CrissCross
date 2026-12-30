// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <see cref="AnimationFactorToValueConverter"/>.</summary>
public sealed class AnimationFactorToValueConverterPropertyTests
{
    /// <summary>The result is the value times the factor, negated on request.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_ScalesByTheFactor() =>
        await Assert.That(PropertyCheck.Holds(
            Gen.Select(ValidValues.Number, ValidValues.Fraction, Gen.Bool, Drawn.Of),
            static input =>
            {
                var (complete, factor, negate) = input;
                var result = new AnimationFactorToValueConverter().Convert([complete, factor], negate ? "negative" : null);
                const double Error = 1e-6;
                return Math.Abs((double)result - (negate ? -(complete * factor) : complete * factor)) <= Error;
            }) > 0).IsTrue();
}
