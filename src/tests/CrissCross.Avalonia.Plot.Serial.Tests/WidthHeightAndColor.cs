// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>CopyToClipboardCopiesThePicture</c> and the tests like it compare: width, height and color.</summary>
/// <param name="Width">The width.</param>
/// <param name="Height">The height.</param>
/// <param name="Color">The color.</param>
[System.Diagnostics.DebuggerDisplay("WidthHeightAndColor: {ToString(),nq}")]
internal readonly record struct WidthHeightAndColor(int Width, int Height, string Color);
