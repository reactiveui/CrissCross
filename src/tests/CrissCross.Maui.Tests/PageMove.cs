// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Tests;

/// <summary>A way of moving through a shell, with the number it uses.</summary>
/// <param name="Kind">The way of moving.</param>
/// <param name="Value">The history limit, or which view to show.</param>
[System.Diagnostics.DebuggerDisplay("PageMove: {Kind} {Value}")]
internal readonly record struct PageMove(NavigationShellPropertyTests.Move Kind, int Value);
