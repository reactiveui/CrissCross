// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>The line spacing and font metrics of a paint.</summary>
/// <param name="LineHeight">The distance between lines of text.</param>
/// <param name="Metrics">The font metrics.</param>
[System.Diagnostics.DebuggerDisplay("TextLineMetrics: {LineHeight}")]
public readonly record struct TextLineMetrics(float LineHeight, SKFontMetrics Metrics);
