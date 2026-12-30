// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.InteractionCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>KeyboardState</c>.</summary>
public sealed class KeyboardStatePropertyTests
{
    /// <summary>Checks the held keys are those pressed and not yet released, however their names are written.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task KeyboardState_HoldsThePressedKeys()
    {
        var change = Gen.Select(Gen.Int[0, SampleKeys.Length - 1], Gen.Bool, Drawn.Of);

        var checks = PropertyCheck.Holds(change.Array[0, InteractionCases.Changes], static changes =>
        {
            var state = new KeyboardState();
            var held = new HashSet<string>(StringComparer.Ordinal);
            var matches = true;
            foreach (var (index, press) in changes)
            {
                var key = SampleKeys[index];
                if (press)
                {
                    state.Add(key);
                    _ = held.Add(key.Name);
                }
                else
                {
                    state.Remove(key);
                    _ = held.Remove(key.Name);
                }

                matches &= InteractionCases.Matches(state, held);
            }

            state.Reset();
            return matches && state.PressedKeyCount == 0 && state.ToString() == "KeyState with 0 pressed key";
        });

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(new Key("CTRL")).IsEqualTo(StandardKeys.Control);
    }
}
