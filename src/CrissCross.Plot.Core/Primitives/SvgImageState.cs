// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot;

/// <summary>The canvas of a drawing that is being made.</summary>
/// <param name="Canvas">The canvas, or nothing once the drawing is finished.</param>
internal readonly record struct SvgImageState(SKCanvas? Canvas);
