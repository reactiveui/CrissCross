// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>The two radii of an ellipse, in coordinate units.</summary>
/// <param name="X">The horizontal radius.</param>
/// <param name="Y">The vertical radius.</param>
[System.Diagnostics.DebuggerDisplay("EllipseRadii: {X} {Y}")]
public readonly record struct EllipseRadii(double X, double Y);
