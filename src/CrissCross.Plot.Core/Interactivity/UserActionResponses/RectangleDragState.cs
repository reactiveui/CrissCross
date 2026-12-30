// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Interactivity.UserActionResponses;

/// <summary>A drag that draws a zoom rectangle.</summary>
/// <param name="MouseDown">Where the button went down.</param>
/// <param name="Plot">The plot being dragged over, or nothing.</param>
internal readonly record struct RectangleDragState(Pixel MouseDown, Plot? Plot);
