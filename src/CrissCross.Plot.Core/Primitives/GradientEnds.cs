// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot;

/// <summary>The sides of the data area that a gradient runs between.</summary>
/// <param name="Start">Where the gradient starts.</param>
/// <param name="End">Where the gradient ends.</param>
internal readonly record struct GradientEnds(Alignment Start, Alignment End);
