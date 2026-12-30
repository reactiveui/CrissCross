// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot;

/// <summary>A gradient color position and its place in the list it came from.</summary>
/// <param name="ColorPosition">The color and position.</param>
/// <param name="OriginalIndex">The place in the list.</param>
internal readonly record struct OrderedColorPosition(AxisGradientColorPosition ColorPosition, int OriginalIndex);
