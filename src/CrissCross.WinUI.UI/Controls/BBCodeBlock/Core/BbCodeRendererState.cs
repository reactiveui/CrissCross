// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.BBCode;
#else
namespace CrissCross.WinUI.UI.Controls.BBCode;
#endif

/// <summary>The values of a <see cref="BbCodeRenderer"/> that change.</summary>
internal readonly record struct BbCodeRendererState
{
    /// <summary>Gets the horizontal space taken by the elements around the current node.</summary>
    internal double Inset { get; init; }

    /// <summary>Gets a value indicating whether links must be plain colored text, because they are in another link or in a copy.</summary>
    internal bool AreLinksOff { get; init; }

    /// <summary>Gets a value indicating whether the content is in a blurred block. Each blurred block copies its content, so nested ones would multiply the copies.</summary>
    internal bool IsBlurred { get; init; }

    /// <summary>Gets how many formatted tags surround the one being added.</summary>
    internal int Depth { get; init; }

    /// <summary>Gets how many block tags surround the one being added.</summary>
    internal int BlockDepth { get; init; }
}
