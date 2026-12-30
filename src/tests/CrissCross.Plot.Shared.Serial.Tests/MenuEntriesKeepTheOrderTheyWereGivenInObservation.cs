// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>MenuEntriesKeepTheOrderTheyWereGivenIn</c> and the tests like it compare: added and map result.</summary>
/// <param name="Added">The added.</param>
/// <param name="MapResult">The map result.</param>
[System.Diagnostics.DebuggerDisplay("MenuEntriesKeepTheOrderTheyWereGivenInObservation: {ToString(),nq}")]
internal readonly record struct MenuEntriesKeepTheOrderTheyWereGivenInObservation(string[] Added, string[] MapResult);
