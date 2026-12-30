// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.AxisRules;

/// <summary>The parts of an axis that rules hold in place.</summary>
/// <param name="Whole">Whether both edges are locked by one rule.</param>
/// <param name="Start">Whether the left or bottom edge is locked.</param>
/// <param name="End">Whether the right or top edge is locked.</param>
internal readonly record struct AxisLocks(bool Whole, bool Start, bool End);
