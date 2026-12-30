// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using CrissCross.Plot.DataSources;

namespace CrissCross.Plot;

/// <summary>Evenly spaced samples that can give the value range of any run of them.</summary>
public interface ISampleRangeSource
{
    /// <summary>Gets or sets the distance between samples.</summary>
    double Period { get; set; }

    /// <summary>Gets or sets the position of the first sample.</summary>
    double XOffset { get; set; }

    /// <summary>Gets or sets the value added to every sample.</summary>
    double YOffset { get; set; }

    /// <summary>Gets or sets the factor every sample is multiplied by.</summary>
    double YScale { get; set; }

    /// <summary>Gets the first index that is drawn.</summary>
    int MinRenderIndex { get; }

    /// <summary>Gets the last index that is drawn.</summary>
    int MaxRenderIndex { get; }

    /// <summary>Gets the lowest and highest sample of an inclusive index range, before scale and offset.</summary>
    /// <param name="firstIndex">The first index.</param>
    /// <param name="lastIndex">The last index.</param>
    /// <returns>The range.</returns>
    SignalRangeY GetLimitsY(int firstIndex, int lastIndex);
}
