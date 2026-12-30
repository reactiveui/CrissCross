// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Colors</c>.</summary>
public sealed partial class ColorsPropertyTests
{
    /// <summary>Checks each set of colors is that of its palette, with no color twice.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TheNamedSets_AreThoseOfTheirPalettes()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, Reach], static input =>
        {
            var sets = new[] { Colors.Category10, Colors.Category20, Colors.ColorblindFriendly, Colors.ColorblindFriendlyDark };
            IPalette[] palettes = [new Palettes.Category10(), new Palettes.Category20(), new Palettes.ColorblindFriendly(), new Palettes.ColorblindFriendlyDark()];
            var right = true;
            for (var i = 0; i < sets.Length; i++)
            {
                var at = input % sets[i].Count;
                var other = (input + 1) % sets[i].Count;
                right &= sets[i].Count == palettes[i].Colors.Length && sets[i][at] == palettes[i].Colors[at] && sets[i][at] != sets[i][other];
            }

            return right;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
