// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks the value that holds a navigation host name over generated values.</summary>
public sealed class NavigationHostNameStatePropertyTests
{
    /// <summary>Checks the state keeps what it is given and compares by value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task KeepsItsValues()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Gen.String.Null(), Gen.Bool, Drawn.Of), static input =>
        {
            var (name, isGenerated) = input;
            var state = new NavigationHostNameState(name, isGenerated);
            return state.Name == name
                && state.IsGenerated == isGenerated
                && state == new NavigationHostNameState(name, isGenerated)
                && state != state with { IsGenerated = !isGenerated };
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
