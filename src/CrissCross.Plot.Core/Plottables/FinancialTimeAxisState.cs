// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Plottables;

/// <summary>The spacing a financial time axis last chose for its labels.</summary>
/// <param name="WidthOfCandle">The width of one candle in pixels.</param>
/// <param name="StartIndex">The index of the first label, or -1 to choose again.</param>
/// <param name="CandlesToSkip">The number of candles between labels.</param>
internal readonly record struct FinancialTimeAxisState(double WidthOfCandle, int StartIndex, int CandlesToSkip);
