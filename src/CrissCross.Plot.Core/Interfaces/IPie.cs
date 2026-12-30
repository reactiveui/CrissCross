// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>A plot of slices around the origin.</summary>
public interface IPie : IPlottable, IManagesAxisLimits, IHasLine
{
    /// <summary>Gets the slices.</summary>
    IList<PieSlice> Slices { get; }

    /// <summary>Gets or sets the angle the first slice starts at.</summary>
    Angle Rotation { get; set; }

    /// <summary>Gets or sets the space kept around the slices.</summary>
    double Padding { get; set; }

    /// <summary>Gets or sets the distance of the slice labels, as a share of the radius.</summary>
    double SliceLabelDistance { get; set; }
}
