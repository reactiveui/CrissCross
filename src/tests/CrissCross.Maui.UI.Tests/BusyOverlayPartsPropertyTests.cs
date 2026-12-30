// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the value that holds the template parts of a busy overlay.</summary>
public sealed class BusyOverlayPartsPropertyTests
{
    /// <summary>The longest sequence of changes.</summary>
    private const int MaximumSteps = 5;

    /// <summary>Checks a new part replaces the old one and never changes an earlier copy.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_KeepEarlierCopies()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Bool.Array[0, MaximumSteps], static changes =>
        {
            ActivityIndicator part = new();
            BusyOverlayParts state = new(part);
            foreach (var replace in changes)
            {
                var earlier = state;
                var next = replace ? new() : part;
                state = state with { Activity = next };
                if (!ReferenceEquals(earlier.Activity, part) || !ReferenceEquals(state.Activity, next))
                {
                    return false;
                }

                part = next;
            }

            return state == new BusyOverlayParts(part);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
