// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot;

/// <summary>A color and the name it is known by.</summary>
/// <param name="Name">The qualified name, such as <c>Colors.Red</c>.</param>
/// <param name="Value">The color.</param>
[System.Diagnostics.DebuggerDisplay("NamedColor: {Name} {Value}")]
public readonly record struct NamedColor(string Name, Color Value);
