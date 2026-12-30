// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.Decoding;
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls.Decoding;
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The values that change while the instance is in use.</summary>
/// <param name="CancellationTokenSource">Signals the active playback loop to stop.</param>
/// <param name="PreviousFrame">The last rendered frame, whose disposal rule the renderer applies before drawing the next frame.</param>
/// <param name="PreviousFrameIndex">The last rendered frame index, used to detect a return to the start of the sequence.</param>
/// <param name="IsStarted">Indicates whether a playback loop has been started for the current run.</param>
/// <param name="CurrentFrameIndex">The zero-based index of the current frame.</param>
internal readonly record struct AnimatorState(
    CancellationTokenSource? CancellationTokenSource,
    GifFrame? PreviousFrame,
    int PreviousFrameIndex,
    bool IsStarted,
    int CurrentFrameIndex);
