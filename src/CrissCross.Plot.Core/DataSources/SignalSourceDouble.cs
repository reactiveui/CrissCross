// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.DataSources;

/// <summary>Evenly spaced samples read from a list of doubles.</summary>
/// <param name="ys">The samples.</param>
/// <param name="period">The distance between samples.</param>
[System.Diagnostics.DebuggerDisplay("SignalSourceDouble: {Length}")]
public partial class SignalSourceDouble(IReadOnlyList<double> ys, double period) : ISampledSignalSource
{
    /// <summary>The samples.</summary>
    private readonly IReadOnlyList<double> _ys = ys;
}
