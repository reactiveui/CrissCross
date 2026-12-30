// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.SourceGenerators.Tests;

/// <summary>Checks the value that holds what has been found while a type is read.</summary>
public sealed class TrackedReadStatePropertyTests
{
    /// <summary>The longest sequence of changes.</summary>
    private const int MaximumSteps = 10;

    /// <summary>Checks the value holds the latest expression and never changes an earlier copy.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_KeepEarlierCopies()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.String.Null().Array[0, MaximumSteps], static changes =>
        {
            TrackedReadState state = default;
            string? held = null;
            foreach (var change in changes)
            {
                var earlier = state;
                state = state with { ReadId = change };
                if (earlier.ReadId != held || state != new TrackedReadState(change))
                {
                    return false;
                }

                held = change;
            }

            return true;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
