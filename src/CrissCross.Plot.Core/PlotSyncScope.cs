// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <summary>Keeps a plot's items and axis limits still until it is disposed. Get one from <see cref="Plot.EnterSync"/>.</summary>
[System.Diagnostics.DebuggerDisplay("PlotSyncScope")]
public readonly ref struct PlotSyncScope
{
    /// <summary>The held gate.</summary>
    private readonly Lock _gate;

    /// <summary>Initializes a new instance of the <see cref="PlotSyncScope"/> struct and enters the gate.</summary>
    /// <param name="gate">The gate of the plot.</param>
    internal PlotSyncScope(Lock gate)
    {
        PlotGate.Enter(gate);
        _gate = gate;
    }

    /// <summary>Leaves the gate.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose() => PlotGate.Exit(_gate);

    /// <summary>Tells whether this thread holds a gate.</summary>
    /// <param name="gate">The gate of the plot.</param>
    /// <returns>Whether the gate is held.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsEntered(Lock gate) => PlotGate.IsHeld(gate);
}
