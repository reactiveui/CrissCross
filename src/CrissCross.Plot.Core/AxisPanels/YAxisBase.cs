// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.AxisPanels;

/// <summary>A base for a vertical axis of your own: supply the edge and tick generator.</summary>
[System.Diagnostics.DebuggerDisplay("YAxisBase: {Edge}")]
public abstract partial class YAxisBase : IYAxis, IStandardAxis
{
}
