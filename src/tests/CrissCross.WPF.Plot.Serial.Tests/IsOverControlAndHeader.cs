// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>ShowContextMenuOpensTheMenuOverADrawnPlot</c> and the tests like it compare: is over control and header.</summary>
/// <param name="IsOverControl">The is over control.</param>
/// <param name="Header">The header.</param>
[System.Diagnostics.DebuggerDisplay("IsOverControlAndHeader: {ToString(),nq}")]
internal readonly record struct IsOverControlAndHeader(bool IsOverControl, string? Header);
