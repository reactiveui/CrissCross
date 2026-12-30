// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Tests;

/// <summary>What <c>ItemPanelLeavesOutMissingValues</c> and the tests like it compare: item name, color and has root.</summary>
/// <param name="ItemName">The item name.</param>
/// <param name="Color">The color.</param>
/// <param name="HasRoot">The has root.</param>
[System.Diagnostics.DebuggerDisplay("ItemNameColorAndHasRoot: {ToString(),nq}")]
internal readonly record struct ItemNameColorAndHasRoot(string ItemName, string Color, bool HasRoot);
