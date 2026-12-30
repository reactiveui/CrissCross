// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot;

/// <summary>The areas of a drawing.</summary>
/// <param name="Layout">The layout.</param>
/// <param name="ScaledFigureRect">The figure in scaled pixels.</param>
/// <param name="DataRect">The data area.</param>
internal readonly record struct RenderPackState(Layout Layout, PixelRect ScaledFigureRect, PixelRect DataRect);
