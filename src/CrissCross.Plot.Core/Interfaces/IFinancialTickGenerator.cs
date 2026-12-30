// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Generates ticks for financial time axes.</summary>
/// <remarks>
/// The built-in generators mark Gregorian months and years, whatever calendar the current culture uses, because that is
/// how the data is dated. A culture whose calendar has months of its own names them in its Gregorian calendar.
/// </remarks>
public interface IFinancialTickGenerator
{
    /// <summary>Gets labeled tick positions within the specified date-index range.</summary>
    /// <param name="dateTimes">The date values represented by the axis.</param>
    /// <param name="minIndexInView">The first date index in view.</param>
    /// <param name="maxIndexInView">The last date index in view.</param>
    /// <returns>Tick positions paired with their labels.</returns>
    List<FinancialTick> GetTicks(DateTimeOffset[] dateTimes, int minIndexInView, int maxIndexInView);
}
