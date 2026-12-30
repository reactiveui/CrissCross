// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.DataSources;

/// <summary>Evenly spaced samples read from an array of a numeric type.</summary>
/// <typeparam name="T">The sample type.</typeparam>
/// <param name="ys">The samples.</param>
/// <param name="period">The distance between samples.</param>
[System.Diagnostics.DebuggerDisplay("SignalSourceGenericArray: {Length}")]
public partial class SignalSourceGenericArray<T>(T[] ys, double period) : ISampledSignalSource
{
    /// <summary>The samples.</summary>
    private readonly T[] _ys = ys;
}
