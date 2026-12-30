// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>A price bar and its place in the data.</summary>
/// <param name="Index">The index in the data.</param>
/// <param name="Ohlc">The price bar.</param>
[System.Diagnostics.DebuggerDisplay("IndexedOhlc: {Index}")]
public readonly record struct IndexedOhlc(int Index, OHLC Ohlc);
