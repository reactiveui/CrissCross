// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Holds the animation event handlers of one element.</summary>
internal sealed record AnimationEventHandlers
{
    /// <summary>Gets the handlers for the end of playback.</summary>
    internal AnimationCompletedEventHandler? Completed { get; init; }

    /// <summary>Gets the handlers for the start of playback.</summary>
    internal AnimationStartedEventHandler? Started { get; init; }

    /// <summary>Gets the handlers for download updates.</summary>
    internal DownloadProgressEventHandler? DownloadProgress { get; init; }

    /// <summary>Gets the handlers for failures.</summary>
    internal AnimationErrorEventHandler? Error { get; init; }

    /// <summary>Gets the handlers for a loaded source.</summary>
    internal AnimationLoadedEventHandler? Loaded { get; init; }

    /// <summary>Calls the handlers that match the event data.</summary>
    /// <param name="element">The element that holds the handlers.</param>
    /// <param name="e">The event data. Its type decides which handlers run.</param>
    internal void Invoke(DependencyObject element, IAnimationEventArgs e)
    {
        switch (e)
        {
            case AnimationCompletedEventArgs completed:
            {
                Completed?.Invoke(element, completed);
                break;
            }

            case AnimationStartedEventArgs started:
            {
                Started?.Invoke(element, started);
                break;
            }

            case DownloadProgressEventArgs progress:
            {
                DownloadProgress?.Invoke(element, progress);
                break;
            }

            case AnimationErrorEventArgs error:
            {
                Error?.Invoke(element, error);
                break;
            }

            case AnimationLoadedEventArgs loaded:
            {
                Loaded?.Invoke(element, loaded);
                break;
            }
        }
    }
}
