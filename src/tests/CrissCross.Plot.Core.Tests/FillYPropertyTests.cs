// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Plottables;
using CrissCross.Tests;
using CsCheck;
using Checker = CrissCross.Plot.Hatches.Checker;
using FillY = CrissCross.Plot.Plottables.FillY;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <see cref="FillY"/>.</summary>
public sealed partial class FillYPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That(SettingCheck.Holds(
                static () => new FillY(),
                SettingCheck.Of<FillY, Color>(
                    nameof(FillY.FillHatchColor),
                    Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => new Color(r, g, b)),
                    static (owner, value) => owner.FillHatchColor = value,
                    static owner => owner.FillHatchColor),
                SettingCheck.Of<FillY, IHatch?>(
                    nameof(FillY.FillHatch),
                    Gen.Const(static () => (IHatch)new Checker()).Null(),
                    static (owner, value) => owner.FillHatch = value,
                    static owner => owner.FillHatch),
                SettingCheck.Of<FillY, LinePattern>(
                    nameof(FillY.LinePattern),
                    Gen.OneOf(LinePattern.Solid, LinePattern.Dashed, LinePattern.DenselyDashed, LinePattern.Dotted),
                    static (owner, value) => owner.LinePattern = value,
                    static owner => owner.LinePattern),
                SettingCheck.Of<FillY, Color>(
                    nameof(FillY.MarkerFillColor),
                    Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => new Color(r, g, b)),
                    static (owner, value) => owner.MarkerFillColor = value,
                    static owner => owner.MarkerFillColor),
                SettingCheck.Of<FillY, Color>(
                    nameof(FillY.MarkerLineColor),
                    Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, static (r, g, b) => new Color(r, g, b)),
                    static (owner, value) => owner.MarkerLineColor = value,
                    static owner => owner.MarkerLineColor),
                SettingCheck.Of<FillY, float>(
                    nameof(FillY.MarkerLineWidth),
                    ValidValues.Length.Select(static value => (float)value),
                    static (owner, value) => owner.MarkerLineWidth = value,
                    static owner => owner.MarkerLineWidth)) > 0).IsTrue();
}
