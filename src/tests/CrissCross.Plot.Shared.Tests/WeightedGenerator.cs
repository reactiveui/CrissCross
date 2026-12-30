// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>A generator and how often it is picked against the others it is listed with.</summary>
/// <typeparam name="T">The generated type.</typeparam>
/// <param name="Weight">How often the generator is picked, relative to the others.</param>
/// <param name="Generator">The generator.</param>
[System.Diagnostics.DebuggerDisplay("WeightedGenerator: {Weight}")]
internal readonly record struct WeightedGenerator<T>(int Weight, Gen<T> Generator);
