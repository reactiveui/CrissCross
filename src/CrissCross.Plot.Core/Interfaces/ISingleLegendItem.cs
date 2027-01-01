// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot;

/// <summary>A plotted item whose legend is one entry with its own legend text, so an empty text means it has no entry to show.</summary>
internal interface ISingleLegendItem
{
    /// <summary>Gets the text of the entry.</summary>
    string LegendText { get; }
}
