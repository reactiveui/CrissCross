// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.ControlRules;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using Microsoft.UI.Xaml.Media.Animation;

namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
using Microsoft.UI.Xaml.Media.Animation;

namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using CrissCross.Reactive.WPF.UI.Controls.Decoding;
using CrissCross.Reactive.WPF.UI.Controls.Extensions;

namespace CrissCross.Reactive.WPF.UI.Controls;
#else
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using CrissCross.WPF.UI.Controls.Decoding;
using CrissCross.WPF.UI.Controls.Extensions;

namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public static partial class AnimationBehavior
{
    /// <summary>The animate in design mode property.</summary>
    public static readonly DependencyProperty AnimateInDesignModeProperty = DependencyProperty.RegisterAttached(
        "AnimateInDesignMode",
        typeof(bool),
        typeof(AnimationBehavior),
        new(false, AnimateInDesignModeChanged));

    /// <summary>The animator property.</summary>
    public static readonly DependencyProperty AnimatorProperty = DependencyProperty.RegisterAttached(
        nameof(Animator),
        typeof(Animator),
        typeof(AnimationBehavior),
        new(null));

    /// <summary>The automatic start property.</summary>
    public static readonly DependencyProperty AutoStartProperty = DependencyProperty.RegisterAttached(
        "AutoStart",
        typeof(bool),
        typeof(AnimationBehavior),
        new(true));

    /// <summary>The cache frames in memory property.</summary>
    public static readonly DependencyProperty CacheFramesInMemoryProperty = DependencyProperty.RegisterAttached(
        "CacheFramesInMemory",
        typeof(bool),
        typeof(AnimationBehavior),
        new(false, SourceChanged));

    /// <summary>The repeat behavior property.</summary>
    public static readonly DependencyProperty RepeatBehaviorProperty = DependencyProperty.RegisterAttached(
        nameof(RepeatBehavior),
        typeof(RepeatBehavior),
        typeof(AnimationBehavior),
        new(default(RepeatBehavior), RepeatBehaviorChanged));

    /// <summary>The source stream property.</summary>
    public static readonly DependencyProperty SourceStreamProperty = DependencyProperty.RegisterAttached(
        "SourceStream",
        typeof(Stream),
        typeof(AnimationBehavior),
        new(null, SourceChanged));

    /// <summary>The source URI property.</summary>
    public static readonly DependencyProperty SourceUriProperty = DependencyProperty.RegisterAttached(
        "SourceUri",
        typeof(Uri),
        typeof(AnimationBehavior),
        new(null, SourceChanged));

    /// <summary>The load sequence number used to discard stale animation results.</summary>
    private static readonly DependencyProperty SeqNumProperty = DependencyProperty.RegisterAttached(
        "SeqNum",
        typeof(int),
        typeof(AnimationBehavior),
        new(0));

    /// <summary>Gets the location used to cache downloaded images.</summary>
    public static string DownloadCacheLocation => UriLoader.DownloadCacheLocation;

    /// <summary>Reads whether the image animates in the WPF designer.</summary>
    /// <param name="obj">The object that carries the attached setting.</param>
    /// <returns><c>true</c> to animate in the designer; otherwise, <c>false</c>, the default.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static bool GetAnimateInDesignMode(DependencyObject obj)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        return (bool)obj.GetValue(AnimateInDesignModeProperty);
    }

    /// <summary>Sets whether the image animates in the WPF designer.</summary>
    /// <param name="obj">The object that receives the attached setting.</param>
    /// <param name="value"><c>true</c> for playback in the designer; otherwise, <c>false</c> for a static preview.</param>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static void SetAnimateInDesignMode(DependencyObject obj, bool value)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        obj.SetValue(AnimateInDesignModeProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Sets whether playback starts when the image loads.</summary>
    /// <param name="obj">The object that receives the attached setting.</param>
    /// <param name="value"><c>true</c> to start playback after loading; otherwise, <c>false</c> to show the first frame.</param>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static void SetAutoStart(DependencyObject obj, bool value)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        obj.SetValue(AutoStartProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Sets how frame data is decoded and reloads the source if the setting changes.</summary>
    /// <param name="element">The object that receives the attached setting.</param>
    /// <param name="value"><c>true</c> to preload frame data; otherwise, <c>false</c> to decode frames as needed.</param>
    /// <exception cref="ArgumentNullException"><paramref name="element"/> is null.</exception>
    public static void SetCacheFramesInMemory(DependencyObject element, bool value)
    {
        ArgumentExceptionHelper.ThrowIfNull(element);

        element.SetValue(CacheFramesInMemoryProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Changes the shared download cache location.</summary>
    /// <param name="value">The directory to use for downloaded images.</param>
    public static void SetDownloadCacheLocation(string value) => UriLoader.DownloadCacheLocation = value;

    /// <summary>Sets playback repetition. The animator rewinds if the effective repeat setting changes.</summary>
    /// <param name="obj">The object that carries the attached animator.</param>
    /// <param name="value">The repeat setting. Use the default to follow the source GIF's repeat count.</param>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static void SetRepeatBehavior(DependencyObject obj, RepeatBehavior value)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        obj.SetValue(RepeatBehaviorProperty, value);
    }
}
