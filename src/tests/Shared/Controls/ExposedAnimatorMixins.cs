// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif
/// <summary>Reaches the notifications of an animator.</summary>
public static class ExposedAnimatorMixins
{
    /// <summary>Reaches the notifications of an animator.</summary>
    /// <param name="animator">The animator.</param>
    extension(Animator animator)
    {
        /// <summary>Raises every notification.</summary>
        /// <param name="exception">The reported error.</param>
        internal void ExposedNotify(Exception exception)
        {
            animator.OnAnimationStarted();
            animator.OnCurrentFrameChanged();
            animator.OnError(exception, AnimationErrorKind.Rendering);
            animator.OnAnimationCompleted();
        }
    }
}
