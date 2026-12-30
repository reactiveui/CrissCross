// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.NamedColors;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>NamedColorsBase</c>.</summary>
public sealed class NamedColorsBasePropertyTests
{
    /// <summary>Checks the bare base lists no colors, directly or through its contract, however often it is asked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetAllColors_ListsNoneHoweverOftenAsked()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, Reach], static input =>
        {
            var table = new NamedColorsBase();
            INamedColors contract = table;
            var first = table.GetAllColors();
            var right = true;
            for (var i = 0; i < input; i++)
            {
                right &= contract.GetAllColors().Length == 0;
            }

            return right && first.Length == 0;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
