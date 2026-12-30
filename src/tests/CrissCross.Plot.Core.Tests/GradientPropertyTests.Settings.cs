// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using SKShaderTileMode = SkiaSharp.SKShaderTileMode;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>Gradient</c>.</summary>
public sealed partial class GradientPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<Gradient>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>Gradient</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(Gradient o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "Gradient.GradientType", Member<GradientType>(values), x => o.GradientType = x, () => o.GradientType);
        Expect(problems, "Gradient.StartAngle", AsSingle(values), x => o.StartAngle = x, () => o.StartAngle);
        Expect(problems, "Gradient.EndAngle", AsSingle(values), x => o.EndAngle = x, () => o.EndAngle);
        Expect(problems, "Gradient.TileMode", Member<SKShaderTileMode>(values), x => o.TileMode = x, () => o.TileMode);
        Expect(problems, "Gradient.AlignmentStart", Member<Alignment>(values), x => o.AlignmentStart = x, () => o.AlignmentStart);
        Expect(problems, "Gradient.AlignmentEnd", Member<Alignment>(values), x => o.AlignmentEnd = x, () => o.AlignmentEnd);
    }
}
