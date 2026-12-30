// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks the choice of navigation host names over generated names.</summary>
public sealed class NavigationHostNamingPropertyTests
{
    /// <summary>Any name, with blank ones often.</summary>
    private static readonly Gen<string?> Names = Gen.OneOf(
        Gen.OneOf(null, string.Empty, " ", "\t"),
        Gen.String.Select(static text => (string?)text));

    /// <summary>Checks the stored name wins over the element name, which wins over a generated name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Choose_TakesTheFirstNameThatIsNotBlank()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Names, Names, Gen.Int, Drawn.Of), static input =>
        {
            var (stored, element, hash) = input;
            var chosen = NavigationHostNaming.Choose(stored, element, "Kind", hash);
            if (!string.IsNullOrWhiteSpace(stored))
            {
                return chosen == stored;
            }

            return !string.IsNullOrWhiteSpace(element)
                ? chosen == element
                : chosen == $"__crisscross_navhost_Kind_{hash:X8}";
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks settling stores what choosing gives, and marks a name only if neither name was usable.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settle_StoresTheChosenName()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Names, Names, Gen.Bool, Gen.Int, Drawn.Of), static input =>
        {
            var (stored, element, wasGenerated, hash) = input;
            var state = new NavigationHostNameState(stored, wasGenerated);
            var expected = NavigationHostNaming.Choose(stored, element, "Kind", hash);

            var name = NavigationHostNaming.Settle(ref state, element, "Kind", hash);

            var generated = string.IsNullOrWhiteSpace(stored) ? string.IsNullOrWhiteSpace(element) : wasGenerated;
            return name == expected && state == new NavigationHostNameState(expected, generated);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
