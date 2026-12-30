// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>CopyImageToClipboardGivesAnImageOfTheDrawnSize</c> and the tests like it compare: found, width and height.</summary>
/// <param name="Found">The found.</param>
/// <param name="Width">The width.</param>
/// <param name="Height">The height.</param>
[System.Diagnostics.DebuggerDisplay("FoundWidthAndHeight: {ToString(),nq}")]
internal readonly record struct FoundWidthAndHeight(bool Found, int? Width, int? Height);
