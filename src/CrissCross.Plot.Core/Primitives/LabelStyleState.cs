// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot;

/// <summary>Where a label was last drawn.</summary>
/// <param name="LastRenderPixelRect">The area.</param>
internal readonly record struct LabelStyleState(PixelRect LastRenderPixelRect);
