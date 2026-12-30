// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.MultiplotLayouts;

/// <summary>Where rows were last placed.</summary>
/// <param name="FigureTop">The top of the figure in pixels.</param>
internal readonly record struct DraggableRowsState(float FigureTop);
