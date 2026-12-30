// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>A range with the name of its category.</summary>
/// <param name="Name">The category name.</param>
/// <param name="Range">The range.</param>
[System.Diagnostics.DebuggerDisplay("NamedRange: {Name}")]
public readonly record struct NamedRange(string Name, CoordinateRange Range);
