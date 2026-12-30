// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.TickGenerators;

/// <summary>What <see cref="DateTimeAutomatic"/> chose the last time it made ticks.</summary>
/// <param name="TimeUnit">The unit between ticks, or nothing before the first ticks.</param>
internal readonly record struct DateTimeAutomaticState(ITimeUnit? TimeUnit);
