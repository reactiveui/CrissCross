// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules;

/// <summary>A point of an arc, relative to the top left of the ellipse's bounds.</summary>
/// <param name="X">The distance to the right.</param>
/// <param name="Y">The distance down.</param>
[System.Diagnostics.DebuggerDisplay("ArcPoint: {X}, {Y}")]
internal readonly record struct ArcPoint(double X, double Y);
