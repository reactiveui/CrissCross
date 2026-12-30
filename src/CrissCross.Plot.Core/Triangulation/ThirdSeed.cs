// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Triangulation;

/// <summary>The third point of the first triangle.</summary>
/// <param name="Index">The place of the point.</param>
/// <param name="Radius">The squared radius of the circle through the three points.</param>
internal readonly record struct ThirdSeed(int Index, double Radius);
