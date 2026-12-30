// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the value that holds what changes in a data filter panel.</summary>
public sealed class FilterPanelViewStatePropertyTests
{
    /// <summary>The number of values a change can touch.</summary>
    private const int Members = 4;

    /// <summary>The number that picks a change of the unloaded flag.</summary>
    private const int UnloadedMember = 2;

    /// <summary>The longest sequence of changes.</summary>
    private const int MaximumSteps = 40;

    /// <summary>Checks each change sets one value and leaves the others, as separate variables would.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables()
    {
        var steps = Gen.Select(Gen.Int[0, Members - 1], Gen.Bool, Gen.String.Null(), Drawn.Of).Array[0, MaximumSteps];
        var checkedInputs = PropertyCheck.Holds(steps, static changes =>
        {
            FilterPanelViewState state = default;
            EventHandler? handler = null;
            string? searchText = null;
            var isUnloaded = false;
            var isLoading = false;
            foreach (var (member, set, text) in changes)
            {
                switch (member)
                {
                    case 0:
                    {
                        handler = set ? static (_, _) => { } : null;
                        state = state with { ApplyHandler = handler };
                        break;
                    }

                    case 1:
                    {
                        searchText = text;
                        state = state with { AppliedSearchText = text };
                        break;
                    }

                    case UnloadedMember:
                    {
                        isUnloaded = set;
                        state = state with { IsUnloaded = set };
                        break;
                    }

                    default:
                    {
                        isLoading = set;
                        state = state with { IsLoading = set };
                        break;
                    }
                }

                if (state != new FilterPanelViewState(handler, searchText, isUnloaded, isLoading))
                {
                    return false;
                }
            }

            return true;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
