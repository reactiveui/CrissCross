// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>ClearContentEmptiesTheChartObjects</c> and the tests like it compare: before and count.</summary>
/// <param name="Before">The before.</param>
/// <param name="Count">The count.</param>
[System.Diagnostics.DebuggerDisplay("ClearContentEmptiesTheChartObjectsBeforeAndCount: {ToString(),nq}")]
internal readonly record struct ClearContentEmptiesTheChartObjectsBeforeAndCount(int Before, int Count);
