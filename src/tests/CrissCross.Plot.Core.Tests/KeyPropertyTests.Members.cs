// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>Key</c>.</summary>
public sealed class KeyPropertyTests
{
    /// <summary>Checks keys named alike in any case are the same key.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Name_IgnoresCase()
    {
        var checks = PropertyCheck.Holds(Gen.String[Gen.Char['a', 'z'], 1, Six], static input =>
        {
            var key = new Key(input.ToUpperInvariant());
            return key == new Key(input) && key.Name == input && key != new Key($"{input}x");
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
