// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Reports how much of an image has been downloaded.</summary>
/// <param name="source">The image that waits for the download.</param>
/// <param name="progress">The download percentage, or -1 if the size is unknown.</param>
[DebuggerDisplay("Source: {Source}, {Progress,nq}%")]
public class DownloadProgressEventArgs(object source, int progress) : EventArgs, IAnimationEventArgs
{
    /// <inheritdoc/>
    public object Source { get; } = source;

    /// <inheritdoc/>
    public bool Handled { get; set; }

    /// <summary>Gets or sets the download percentage. It is -1 if the size is unknown.</summary>
    public int Progress { get; set; } = progress;
}
