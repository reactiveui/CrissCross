// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A block of a flow document.</summary>
public interface IFlowBlock
{
    /// <summary>Gets or sets the block margin.</summary>
    Thickness Margin { get; set; }

    /// <summary>Gets or sets the text alignment for the block.</summary>
    TextAlignment TextAlignment { get; set; }
}
