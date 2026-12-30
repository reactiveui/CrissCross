// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>A signal held as evenly spaced samples that can be drawn column by column.</summary>
public interface ISampledSignalSource : ISignalSource, IDataSource, ISampleRangeSource
{
    /// <inheritdoc cref="ISampleRangeSource.Period"/>
    new double Period { get; set; }

    /// <inheritdoc cref="ISampleRangeSource.XOffset"/>
    new double XOffset { get; set; }

    /// <inheritdoc cref="ISampleRangeSource.YOffset"/>
    new double YOffset { get; set; }

    /// <inheritdoc cref="ISampleRangeSource.YScale"/>
    new double YScale { get; set; }

    /// <inheritdoc cref="ISampleRangeSource.MinRenderIndex"/>
    new int MinRenderIndex { get; }

    /// <inheritdoc cref="ISampleRangeSource.MaxRenderIndex"/>
    new int MaxRenderIndex { get; }

    /// <summary>Gets the position of a sample, with offset.</summary>
    /// <param name="index">The sample.</param>
    /// <returns>The position.</returns>
    new double GetX(int index);

    /// <summary>Gets a sample, before scale and offset.</summary>
    /// <param name="index">The sample.</param>
    /// <returns>The value.</returns>
    new double GetY(int index);
}
