// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks that a state record behaves as a set of separate variables whose earlier copies are kept.</summary>
internal static class StateChanges
{
    /// <summary>The longest series of changes.</summary>
    private const int MaximumSteps = 30;

    /// <summary>The largest choice number; members take it modulo their number of values.</summary>
    private const int LastChoice = 11;

    /// <summary>Describes one value of a state record.</summary>
    /// <typeparam name="TState">The state record.</typeparam>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <param name="change">Changes the value with <c>with</c>.</param>
    /// <param name="read">Reads the value.</param>
    /// <param name="values">The values to choose from.</param>
    /// <returns>The description of the value.</returns>
    internal static StateMember<TState> Member<TState, TValue>(
        Func<TState, TValue, TState> change,
        Func<TState, TValue> read,
        TValue[] values) =>
        new(
            (state, choice) => change(state, values[choice % values.Length]),
            state => read(state),
            choice => values[choice % values.Length]);

    /// <summary>Applies random series of changes and compares the state with separate variables.</summary>
    /// <typeparam name="TState">The state record.</typeparam>
    /// <param name="initial">The state each series starts from.</param>
    /// <param name="members">The values of the record.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void Check<TState>(TState initial, params StateMember<TState>[] members) =>
        Gen.Select(Gen.Int[0, members.Length - 1], Gen.Int[0, LastChoice], Drawn.Of).Array[0, MaximumSteps]
            .Sample(steps =>
            {
                var state = initial;
                var variables = Array.ConvertAll(members, member => member.Read(initial));
                var earlier = new List<EarlierState<TState>>(steps.Length);
                foreach (var (member, choice) in steps)
                {
                    earlier.Add(new(state, [.. variables]));
                    state = members[member].Change(state, choice);
                    variables[member] = members[member].Choose(choice);
                    if (!Holds(state, members, variables))
                    {
                        return false;
                    }
                }

                return earlier.TrueForAll(copy => Holds(copy.State, members, copy.Variables));
            });

    /// <summary>Determines whether each value of a state equals its separate variable.</summary>
    /// <typeparam name="TState">The state record.</typeparam>
    /// <param name="state">The state to read.</param>
    /// <param name="members">The values of the record.</param>
    /// <param name="variables">The separate variables, in the order of the members.</param>
    /// <returns><see langword="true"/> when they all match.</returns>
    private static bool Holds<TState>(TState state, StateMember<TState>[] members, object?[] variables)
    {
        for (var index = 0; index < members.Length; index++)
        {
            if (!Equals(members[index].Read(state), variables[index]))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>A state as it was, with the values it held.</summary>
    /// <typeparam name="TState">The type of the state.</typeparam>
    /// <param name="State">The state.</param>
    /// <param name="Variables">The values.</param>
    private readonly record struct EarlierState<TState>(TState State, object?[] Variables);
}
