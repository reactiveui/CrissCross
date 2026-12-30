// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.ControlRules;

/// <summary>
/// Determines whether the thread can walk content of a depth by recursion, so a raised depth limit cannot turn into a stack overflow,
/// which cannot be caught.
/// </summary>
internal static class DepthGuard
{
    /// <summary>The depth that every thread can walk, which is not measured.</summary>
    private const int SafeDepth = 64;

    /// <summary>The stack that one level of a walk is allowed, which is more than the walks of the controls use.</summary>
    private const int FrameBytes = 1024;

    /// <summary>Determines whether a depth is one to measure: each step past the safe depth.</summary>
    /// <param name="depth">The depth.</param>
    /// <returns><see langword="true"/> for one depth in every <see cref="SafeDepth"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsStep(int depth) => depth % SafeDepth == 0;

    /// <summary>Determines whether the thread has the stack to walk a depth and the step after it.</summary>
    /// <param name="depth">The depth.</param>
    /// <returns><see langword="true"/> when it has.</returns>
    internal static bool CanReach(int depth) => depth < SafeDepth || Descend(depth + SafeDepth);

    /// <summary>Refuses a depth that the thread cannot walk.</summary>
    /// <param name="depth">The depth.</param>
    /// <exception cref="InvalidDataException">The content is nested more deeply than the thread can walk.</exception>
    internal static void Ensure(int depth)
    {
        if (CanReach(depth))
        {
            return;
        }

        throw new InvalidDataException("The content is nested more deeply than can be read.");
    }

    /// <summary>Uses the stack of a number of levels, stopping when it runs short.</summary>
    /// <param name="levels">The levels to go.</param>
    /// <returns><see langword="true"/> when the last level was reached.</returns>
    private static bool Descend(int levels)
    {
        Span<byte> frame = stackalloc byte[FrameBytes];
        frame[levels % FrameBytes] = 1;
        if (!RuntimeHelpers.TryEnsureSufficientExecutionStack())
        {
            return false;
        }

        // The frame is read after the call, so the call cannot reuse it.
        return levels <= 0 || (Descend(levels - 1) && frame[levels % FrameBytes] == 1);
    }
}
