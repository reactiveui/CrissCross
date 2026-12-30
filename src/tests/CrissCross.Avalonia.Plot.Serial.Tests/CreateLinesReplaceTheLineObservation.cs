// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>CreateLinesReplaceTheLine</c> and the tests like it compare: vertical, horizontal, kept and is disposed.</summary>
/// <param name="Vertical">The vertical.</param>
/// <param name="Horizontal">The horizontal.</param>
/// <param name="Kept">The kept.</param>
/// <param name="IsDisposed">The is disposed.</param>
[System.Diagnostics.DebuggerDisplay("CreateLinesReplaceTheLineObservation: {ToString(),nq}")]
internal readonly record struct CreateLinesReplaceTheLineObservation(bool Vertical, bool Horizontal, bool Kept, bool IsDisposed);
