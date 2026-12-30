// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>LoggerTakesOnlyTheNameFromDataWithPositions</c> and the tests like it compare: count and item name.</summary>
/// <param name="Count">The count.</param>
/// <param name="ItemName">The item name.</param>
[System.Diagnostics.DebuggerDisplay("CountAndItemName: {ToString(),nq}")]
internal readonly record struct CountAndItemName(int Count, string? ItemName);
