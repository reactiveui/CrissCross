// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace CrissCross.Tests;

/// <summary>Runs CsCheck properties and reports how many inputs they checked.</summary>
internal static class PropertyCheck
{
    /// <summary>The inputs to draw for a cheap rule.</summary>
    private const int DefaultIterations = 2_000;

    /// <summary>The inputs to draw for a rule that takes long for each input, such as one that draws a plot.</summary>
    private const int SlowRuleIterations = 100;

    /// <summary>Checks a rule against generated inputs. A broken rule throws with the smallest failing input.</summary>
    /// <typeparam name="T">The input type.</typeparam>
    /// <param name="inputs">The input generator.</param>
    /// <param name="rule">The rule that must hold for every input.</param>
    /// <param name="threads">The number of threads, or -1 for every processor. The test runner already fills the processors with tests.</param>
    /// <returns>The number of inputs checked, so a test can assert that the rule ran.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static long Holds<T>(Gen<T> inputs, Func<T, bool> rule, int threads = 1) => Check(inputs, rule, DefaultIterations, threads);

    /// <summary>
    /// Checks a rule that takes long for each input against fewer generated inputs, so the whole run stays short on a
    /// machine with few processors. A broken rule throws with the smallest failing input.
    /// </summary>
    /// <typeparam name="T">The input type.</typeparam>
    /// <param name="inputs">The input generator.</param>
    /// <param name="rule">The rule that must hold for every input.</param>
    /// <returns>The number of inputs checked, so a test can assert that the rule ran.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static long HoldsForSlowRule<T>(Gen<T> inputs, Func<T, bool> rule) => Check(inputs, rule, SlowRuleIterations, 1);

    /// <summary>Checks a rule against a number of generated inputs.</summary>
    /// <typeparam name="T">The input type.</typeparam>
    /// <param name="inputs">The input generator.</param>
    /// <param name="rule">The rule that must hold for every input.</param>
    /// <param name="iterations">The number of inputs to draw.</param>
    /// <param name="threads">The number of threads, or -1 for every processor.</param>
    /// <returns>The number of inputs checked.</returns>
    private static long Check<T>(Gen<T> inputs, Func<T, bool> rule, int iterations, int threads)
    {
        long count = 0;
        inputs.Sample(
            input =>
            {
                _ = Interlocked.Increment(ref count);
                return rule(input);
            },
            iter: iterations,
            threads: threads);
        return Interlocked.Read(ref count);
    }
}
