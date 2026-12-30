// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot;

/// <summary>What a legend measured when last drawn.</summary>
/// <param name="LastRenderSize">The size.</param>
internal readonly record struct LegendState(PixelSize LastRenderSize);
