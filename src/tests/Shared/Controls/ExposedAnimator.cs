// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;
using Microsoft.UI.Xaml.Media.Animation;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.Decoding;
using Microsoft.UI.Xaml.Media.Animation;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using System.Windows.Media.Animation;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.Decoding;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows.Media.Animation;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Controls.Decoding;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Makes animators the way the tests need them and reaches their notifications.</summary>
public static class ExposedAnimator
{
    /// <summary>Makes an animator that decodes frames as it plays.</summary>
    /// <param name="stream">The image.</param>
    /// <param name="metadata">The decoded description of the image.</param>
    /// <returns>The animator.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static Animator Create(Stream stream, in GifDataStream metadata) =>
        Create(stream, metadata, ControlResourceLimits.Default);

    /// <summary>Makes an animator with limits.</summary>
    /// <param name="stream">The image.</param>
    /// <param name="metadata">The decoded description of the image.</param>
    /// <param name="limits">The limits on the animation.</param>
    /// <returns>The animator.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static Animator Create(Stream stream, in GifDataStream metadata, ControlResourceLimits limits) =>
        Build(stream, null, metadata, false, limits);

    /// <summary>Makes an animator that loads every frame up front.</summary>
    /// <param name="stream">The image.</param>
    /// <param name="sourceUri">The address the stream came from, which makes the animator close it, or null.</param>
    /// <param name="metadata">The decoded description of the image.</param>
    /// <returns>The animator.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static Animator Create(Stream stream, Uri? sourceUri, in GifDataStream metadata) =>
        Build(stream, sourceUri, metadata, true, ControlResourceLimits.Default);

    /// <summary>Makes an animator that reports itself as what it plays and plays once.</summary>
    /// <param name="stream">The image.</param>
    /// <param name="sourceUri">The address the stream came from, or null.</param>
    /// <param name="metadata">The decoded description of the image.</param>
    /// <param name="cacheFrameDataInMemory">Whether frames are decoded ahead.</param>
    /// <param name="limits">The limits on the animation.</param>
    /// <returns>The animator.</returns>
    private static Animator Build(
        Stream stream,
        Uri? sourceUri,
        in GifDataStream metadata,
        bool cacheFrameDataInMemory,
        ControlResourceLimits limits)
    {
        Animator? made = null;
        AnimatorHost host = new(null, () => made!, static () => new RepeatBehavior(1));
        made = new(stream, sourceUri, metadata, new RepeatBehavior(1), cacheFrameDataInMemory, limits, host);
        return made;
    }
}
