// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Plottables;

/// <summary>Where a drag began.</summary>
/// <param name="DragFrom">The place the pointer started.</param>
/// <param name="BeforeDrag">The position of the item before it moved.</param>
internal readonly record struct DragState(Coordinates DragFrom, Coordinates BeforeDrag);
