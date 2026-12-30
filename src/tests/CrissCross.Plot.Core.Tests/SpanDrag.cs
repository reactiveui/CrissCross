// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>One drag of a span: where its edges are, where the pointer goes, and what the span allows.</summary>
/// <param name="First">The first edge.</param>
/// <param name="Second">The second edge.</param>
/// <param name="Pointer">Where the pointer takes hold.</param>
/// <param name="Target">Where the pointer lets go.</param>
/// <param name="IsResizable">Whether the edges may be moved.</param>
/// <param name="IsDraggable">Whether the whole span may be moved.</param>
/// <param name="IsVertical">Whether the span runs across the X axis.</param>
internal readonly record struct SpanDrag(int First, int Second, int Pointer, int Target, bool IsResizable, bool IsDraggable, bool IsVertical);
