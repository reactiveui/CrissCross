// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Reports that an image shows its source.</summary>
/// <param name="source">The image that loaded its source.</param>
[DebuggerDisplay("Source: {Source}")]
public class AnimationLoadedEventArgs(object source) : EventArgs, IAnimationEventArgs
{
    /// <inheritdoc/>
    public object Source { get; } = source;

    /// <inheritdoc/>
    public bool Handled { get; set; }
}
