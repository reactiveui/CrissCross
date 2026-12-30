// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Rendering;

/// <summary>What has been drawn.</summary>
/// <param name="LastRender">The details of the last drawing.</param>
/// <param name="RenderCount">The number of drawings.</param>
/// <param name="IsRendering">Whether a drawing is running.</param>
internal readonly record struct RenderManagerState(RenderDetails LastRender, int RenderCount, bool IsRendering);
