// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.Plottables;
using Marker = CrissCross.Plot.Plottables.Marker;

namespace CrissCross.Plot.Core.Tests;

/// <summary>
/// Calls members that source cannot name without a warning, mostly those kept only for compiled callers. The calls are
/// bound when compiled, so nothing is looked up by reflection.
/// </summary>
internal static class OlderCalls
{
    /// <summary>Gets <c>Marker.Position</c>.</summary>
    /// <param name="target">The owner.</param>
    /// <returns>The position.</returns>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Position")]
    internal static extern Coordinates Position(Marker target);

    /// <summary>Gets <c>Marker.Coordinates</c>.</summary>
    /// <param name="target">The owner.</param>
    /// <returns>The position.</returns>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Coordinates")]
    internal static extern Coordinates CoordinatesOf(Marker target);

    /// <summary>Gets <c>LabelStyle.Padding</c>.</summary>
    /// <param name="target">The owner.</param>
    /// <returns>The padding.</returns>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Padding")]
    internal static extern float Padding(LabelStyle target);
}
