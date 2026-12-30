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

/// <summary>Checks the rules of <see cref="ProgressThicknessConverter"/>.</summary>
public sealed partial class ProgressThicknessConverterPropertyTests
{
    /// <summary>A finite height of zero or more gives an eighth of it; any other gives twelve.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_GivesAnEighthOfAUsableHeight() =>
        await Assert.That(PropertyCheck.Holds(
            Gen.OneOf(Gen.Double, ValidValues.Length),
            static height =>
            {
                const double Eighth = 0.125;
                const double Fallback = 12D;
                var result = (double)new ProgressThicknessConverter().Convert(height, typeof(double), null!, string.Empty);
                const double Error = 1e-6;
                return Math.Abs(result - (double.IsFinite(height) && height >= 0 ? height * Eighth : Fallback)) <= Error;
            }) > 0).IsTrue();
}
