// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.DataGenerators;

/// <summary>Where a walk has reached.</summary>
/// <param name="Last">The newest value.</param>
internal readonly record struct RandomWalkerState(double Last);
