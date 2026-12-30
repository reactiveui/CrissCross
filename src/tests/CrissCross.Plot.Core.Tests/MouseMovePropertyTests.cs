// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActions;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.InteractionCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>MouseMove</c>.</summary>
public sealed class MouseMovePropertyTests
{
    /// <summary>Checks each action says what happened, where, and when.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Actions_DescribeThemselves()
    {
        var checks = PropertyCheck.Holds(
            Gen.Select(
            Gen.Int[0, InteractionCases.Width],
            Gen.Int[0, InteractionCases.Height],
            Gen.String[Gen.Char.AlphaNumeric, 1, InteractionCases.Changes],
            Drawn.Of),
            static input =>
        {
            var (x, y, name) = input;
            var pixel = new Pixel(x, y);
            var key = new Key(name);
            return Buttons(pixel) && Wheels(pixel) && Keys(key)
                && InteractionCases.Describes(new MouseMove(pixel), "mouse", $"mouse moved to {pixel}")
                && new MouseMove(pixel).Pixel == pixel
                && InteractionCases.Describes(new Unknown(name, x.ToString(System.Globalization.CultureInfo.CurrentCulture)), name, x.ToString(System.Globalization.CultureInfo.CurrentCulture))
                && InteractionCases.Describes(new Unknown(name, null), name, string.Empty);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
