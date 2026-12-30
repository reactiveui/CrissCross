// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>FixedLinesAreNotDragged</c> and the tests like it compare: cursor and y.</summary>
/// <param name="Cursor">The cursor.</param>
/// <param name="Y">The y.</param>
[System.Diagnostics.DebuggerDisplay("CursorAndY: {ToString(),nq}")]
internal readonly record struct CursorAndY(string? Cursor, double Y);
