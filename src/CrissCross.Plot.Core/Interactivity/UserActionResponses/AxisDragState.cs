// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Interactivity.UserActionResponses;

/// <summary>A drag that pans or zooms the axes.</summary>
/// <param name="MouseDown">Where the button went down.</param>
/// <param name="Remembered">The limits when the drag began, or nothing when there is no drag.</param>
internal readonly record struct AxisDragState(Pixel MouseDown, MultiAxisLimits? Remembered);
