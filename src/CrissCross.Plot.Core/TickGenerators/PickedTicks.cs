// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.TickGenerators;

/// <summary>The ticks a generator picked the last time it was asked.</summary>
/// <param name="Ticks">The ticks.</param>
internal readonly record struct PickedTicks(Tick[] Ticks)
{
    /// <summary>Gets the state of a generator that has not been asked.</summary>
    internal static PickedTicks None => new([]);
}
