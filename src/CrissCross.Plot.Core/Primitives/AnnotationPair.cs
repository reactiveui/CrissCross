// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Plot.Plottables;

namespace CrissCross.Plot;

/// <summary>Two annotations placed as one block of background text.</summary>
/// <param name="Line1">The upper annotation.</param>
/// <param name="Line2">The lower annotation.</param>
[System.Diagnostics.DebuggerDisplay("AnnotationPair: {Line1}")]
public readonly record struct AnnotationPair(Annotation Line1, Annotation Line2);
