// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the value that holds what changes in a date and time range picker.</summary>
public sealed class RangePickerStatePropertyTests
{
    /// <summary>The number of values a change can touch.</summary>
    private const int Members = 5;

    /// <summary>The number that picks a change of the applying flag.</summary>
    private const int ApplyingMember = 2;

    /// <summary>The number that picks a change of the range shown.</summary>
    private const int DraftMember = 3;

    /// <summary>The longest sequence of changes.</summary>
    private const int MaximumSteps = 40;

    /// <summary>Checks each change sets one value and leaves the others, as separate variables would.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables()
    {
        var steps = Gen.Select(Gen.Int[0, Members - 1], Gen.Bool, Drawn.Of).Array[0, MaximumSteps];
        var checkedInputs = PropertyCheck.Holds(steps, static changes =>
        {
            RangePickerState state = default;
            EventHandler? handler = null;
            var isUnloaded = false;
            var isApplying = false;
            var isStoring = false;
            DateTimeRange? draft = null;
            foreach (var (member, set) in changes)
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
                        isUnloaded = set;
                        state = state with { IsUnloaded = set };
                        break;
                    }

                    case ApplyingMember:
                    {
                        isApplying = set;
                        state = state with { IsApplyingState = set };
                        break;
                    }

                    case DraftMember:
                    {
                        draft = set ? new(DateTimeOffset.UnixEpoch, DateTimeOffset.UnixEpoch) : null;
                        state = state with { Draft = draft };
                        break;
                    }

                    default:
                    {
                        isStoring = set;
                        state = state with { IsStoringInputs = set };
                        break;
                    }
                }

                if (state != new RangePickerState(handler, isUnloaded, isApplying, isStoring, draft))
                {
                    return false;
                }
            }

            return true;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
