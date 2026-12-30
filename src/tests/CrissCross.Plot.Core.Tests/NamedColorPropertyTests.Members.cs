// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>NamedColor</c>.</summary>
public sealed class NamedColorPropertyTests
{
    /// <summary>Checks named colors are equal exactly when their name and color are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NameAndValue_DecideEquality()
    {
        var checks = PropertyCheck.Holds(Tints, static input =>
        {
            var named = new NamedColor("a", input);
            return named == new NamedColor("a", input) && named != named with { Name = "b" } && named != named with { Value = input.Inverted() }
                && named.Value == input && named.Name.Length == 1;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
