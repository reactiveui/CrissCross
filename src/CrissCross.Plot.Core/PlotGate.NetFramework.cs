// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if NETFRAMEWORK
using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <summary>Takes and leaves the gate of a plot, which is a monitor on the .NET Framework.</summary>
[ExcludeFromCodeCoverage]
internal static class PlotGate
{
    /// <summary>Enters a gate, waiting while another thread holds it.</summary>
    /// <param name="gate">The gate.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void Enter(Lock gate) => System.Threading.Monitor.Enter(gate);

    /// <summary>Leaves a gate this thread holds.</summary>
    /// <param name="gate">The gate.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void Exit(Lock gate) => System.Threading.Monitor.Exit(gate);

    /// <summary>Tells whether this thread holds a gate.</summary>
    /// <param name="gate">The gate.</param>
    /// <returns>Whether the gate is held.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsHeld(Lock gate) => System.Threading.Monitor.IsEntered(gate);
}
#endif
