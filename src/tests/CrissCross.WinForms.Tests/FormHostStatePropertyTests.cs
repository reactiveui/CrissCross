// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinForms;
#else
using CrissCross.WinForms;
#endif

namespace CrissCross.WinForms.Tests;

/// <summary>Checks the value that holds the host name of a form.</summary>
public sealed class FormHostStatePropertyTests
{
    /// <summary>The longest sequence of changes.</summary>
    private const int MaximumSteps = 20;

    /// <summary>Checks each change sets one value and leaves the other, as separate variables would.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables()
    {
        var steps = Gen.Select(Gen.Bool, Gen.String.Null(), Gen.Bool, Drawn.Of).Array[0, MaximumSteps];

        await Assert.That(() => steps.Sample(static changes =>
        {
            FormHostState state = default;
            string? name = null;
            var isRegistered = false;
            foreach (var (changesName, nextName, nextRegistered) in changes)
            {
                if (changesName)
                {
                    name = nextName;
                    state = state with { HostName = nextName };
                }
                else
                {
                    isRegistered = nextRegistered;
                    state = state with { IsRegistered = nextRegistered };
                }

                if (state != new FormHostState(name, isRegistered))
                {
                    return false;
                }
            }

            return true;
        })).ThrowsNothing();
    }
}
