// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>SignalKeepsTheNewestPoints</c> and the tests like it compare: first and count.</summary>
/// <param name="First">The first.</param>
/// <param name="Count">The count.</param>
[System.Diagnostics.DebuggerDisplay("FirstAndCount: {ToString(),nq}")]
internal readonly record struct FirstAndCount(Coordinates[] First, int Count);
