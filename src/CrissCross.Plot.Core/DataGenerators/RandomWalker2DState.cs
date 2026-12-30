// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.DataGenerators;

/// <summary>Where a walk on a plane has reached and how fast it moves.</summary>
/// <param name="X">The horizontal position.</param>
/// <param name="Y">The vertical position.</param>
/// <param name="VelocityX">The horizontal speed.</param>
/// <param name="VelocityY">The vertical speed.</param>
internal readonly record struct RandomWalker2DState(double X, double Y, double VelocityX, double VelocityY);
