// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot;

/// <summary>The source of random numbers, replaced when a seed is given.</summary>
/// <param name="Random">The source.</param>
internal readonly record struct RandomDataGeneratorState(SampleRandom Random);
