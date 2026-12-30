// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>StandardKeys</c>.</summary>
public sealed partial class StandardKeysPropertyTests
{
    /// <summary>Checks each modifier is the key of its name, is no arrow, and differs from the others.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AltControlAndShift_AreTheKeysOfThoseNames()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, Two], static input =>
        {
            Key[] keys = [StandardKeys.Alt, StandardKeys.Control, StandardKeys.Shift];
            string[] names = ["ALT", "CTRL", "SHIFT"];
            return keys[input] == new Key(names[input]) && !StandardKeys.IsArrowKey(keys[input]) && keys[input] != keys[(input + 1) % Three];
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
