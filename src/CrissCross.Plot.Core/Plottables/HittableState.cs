// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Plottables;

/// <summary>What a hit test needs from the last drawing.</summary>
/// <param name="LastRender">The last drawing, or nothing.</param>
/// <param name="IsDisposed">Whether the decorator has been disposed.</param>
internal readonly record struct HittableState(RenderPack? LastRender, bool IsDisposed);
