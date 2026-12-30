// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>
/// What <c>ToolbarChangesTheChart</c> and the tests like it compare: is free, is locked, manual, has pointer, pointer after, added and lines after.
/// </summary>
/// <param name="IsFree">The is free.</param>
/// <param name="IsLocked">The is locked.</param>
/// <param name="Manual">The manual.</param>
/// <param name="HasPointer">The has pointer.</param>
/// <param name="PointerAfter">The pointer after.</param>
/// <param name="Added">The added.</param>
/// <param name="LinesAfter">The lines after.</param>
[System.Diagnostics.DebuggerDisplay("ToolbarChangesTheChartObservation: {ToString(),nq}")]
internal readonly record struct ToolbarChangesTheChartObservation(
    bool IsFree,
    bool IsLocked,
    double Manual,
    bool HasPointer,
    bool PointerAfter,
    int Added,
    int LinesAfter);
