// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>ChoicesAreOfferedInOrder</c> and the tests like it compare: first map result and second map result.</summary>
/// <param name="FirstMapResult">The first map result.</param>
/// <param name="SecondMapResult">The second map result.</param>
[System.Diagnostics.DebuggerDisplay("ChoicesAreOfferedInOrderObservation: {ToString(),nq}")]
internal readonly record struct ChoicesAreOfferedInOrderObservation(string[] FirstMapResult, string[] SecondMapResult);
