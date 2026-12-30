// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.AxisRules;

/// <summary>Which ends of a range moved closer to the opposite end of the range before it.</summary>
/// <param name="Start">Whether the start moved in.</param>
/// <param name="End">Whether the end moved in.</param>
internal readonly record struct MovedEnds(bool Start, bool End);
