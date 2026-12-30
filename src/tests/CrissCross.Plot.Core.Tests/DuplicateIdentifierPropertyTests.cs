// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Testing;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>DuplicateIdentifier</c>.</summary>
public sealed class DuplicateIdentifierPropertyTests
{
    /// <summary>Checks names given to things are compared for repeats.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DuplicateNames_AreReported()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Int[0, CatalogueCases.Most], Gen.Int[0, CatalogueCases.Most], Drawn.Of), static input =>
        {
            var (first, second) = input;
            DuplicateIdentifier<int> names = new("name");
            names.Add($"{first}", first);
            names.Add($"{second}", second);
            try
            {
                names.ShouldHaveNoDuplicates();
                return first != second;
            }
            catch (InvalidOperationException)
            {
                return first == second;
            }
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
