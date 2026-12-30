// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross;

/// <summary>The 7 values one case of a property test draws.</summary>
/// <typeparam name="T1">The type of the first value.</typeparam>
/// <typeparam name="T2">The type of the second value.</typeparam>
/// <typeparam name="T3">The type of the third value.</typeparam>
/// <typeparam name="T4">The type of the fourth value.</typeparam>
/// <typeparam name="T5">The type of the fifth value.</typeparam>
/// <typeparam name="T6">The type of the sixth value.</typeparam>
/// <typeparam name="T7">The type of the seventh value.</typeparam>
/// <param name="First">The first value.</param>
/// <param name="Second">The second value.</param>
/// <param name="Third">The third value.</param>
/// <param name="Fourth">The fourth value.</param>
/// <param name="Fifth">The fifth value.</param>
/// <param name="Sixth">The sixth value.</param>
/// <param name="Seventh">The seventh value.</param>
[System.Diagnostics.DebuggerDisplay("Drawn: {First}")]
internal readonly record struct Drawn<T1, T2, T3, T4, T5, T6, T7>(T1 First, T2 Second, T3 Third, T4 Fourth, T5 Fifth, T6 Sixth, T7 Seventh);
