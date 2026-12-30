// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using Microsoft.UI.Xaml.Media.Animation;

namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
using Microsoft.UI.Xaml.Media.Animation;

namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
using System.Windows.Media.Animation;

namespace CrissCross.Reactive.WPF.UI.Controls;
#else
using System.Windows.Media.Animation;

namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Plays the frames of a GIF.</summary>
public interface IAnimator : IDisposable
{
    /// <summary>Occurs when the last repeat of the animation completes.</summary>
    event EventHandler<AnimationCompletedEventArgs>? AnimationCompleted;

    /// <summary>Occurs when the animation starts.</summary>
    event EventHandler<AnimationStartedEventArgs>? AnimationStarted;

    /// <summary>Occurs when another frame is shown.</summary>
    event EventHandler? CurrentFrameChanged;

    /// <summary>Occurs when a frame cannot be drawn.</summary>
    event EventHandler<AnimationErrorEventArgs>? Error;

    /// <summary>Gets the index of the frame shown.</summary>
    int CurrentFrameIndex { get; }

    /// <summary>Gets the number of frames.</summary>
    int FrameCount { get; }

    /// <summary>Gets a value indicating whether the animation has finished.</summary>
    bool IsComplete { get; }

    /// <summary>Gets a value indicating whether the animation is paused.</summary>
    bool IsPaused { get; }

    /// <summary>Pauses the animation.</summary>
    void Pause();

    /// <summary>Starts or resumes the animation.</summary>
    void Play();

    /// <summary>Goes back to the first frame.</summary>
    void Rewind();
}
