// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Media.Animation;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Adds GIF playback and load events to an image through attached properties.</summary>
public static partial class AnimationBehavior
{
    /// <summary>The animation duration property.</summary>
    public static readonly DependencyProperty AnimationDurationProperty = DependencyProperty.RegisterAttached(
        "AnimationDuration",
        typeof(Duration?),
        typeof(AnimationBehavior),
        new(null, SpeedChanged));

    /// <summary>The animation speed ratio property.</summary>
    public static readonly DependencyProperty AnimationSpeedRatioProperty = DependencyProperty.RegisterAttached(
        "AnimationSpeedRatio",
        typeof(double?),
        typeof(AnimationBehavior),
        new(null, SpeedChanged));

    /// <summary>The handlers that an element holds for the events of the images inside it.</summary>
    private static readonly DependencyProperty HandlersProperty = DependencyProperty.RegisterAttached(
        "Handlers",
        typeof(object),
        typeof(AnimationBehavior),
        new(null));

    /// <summary>Adds the animation completed handler.</summary>
    /// <param name="d">The UI element that receives the completion event. Other objects are ignored.</param>
    /// <param name="handler">The callback to register for completion.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddAnimationCompletedHandler(DependencyObject d, AnimationCompletedEventHandler handler)
    {
        if (GetHandlers(d) is not { } handlers)
        {
            return;
        }

        d.SetValue(HandlersProperty, handlers with { Completed = handlers.Completed + handler });
    }

    /// <summary>Adds the animation started handler.</summary>
    /// <param name="d">The UI element that receives the start event. Other objects are ignored.</param>
    /// <param name="handler">The callback to register for playback start.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddAnimationStartedHandler(DependencyObject d, AnimationStartedEventHandler handler)
    {
        if (GetHandlers(d) is not { } handlers)
        {
            return;
        }

        d.SetValue(HandlersProperty, handlers with { Started = handlers.Started + handler });
    }

    /// <summary>Adds the download progress handler.</summary>
    /// <param name="d">The UI element that receives download updates. Other objects are ignored.</param>
    /// <param name="handler">The callback to register for progress updates.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddDownloadProgressHandler(DependencyObject d, DownloadProgressEventHandler handler)
    {
        if (GetHandlers(d) is not { } handlers)
        {
            return;
        }

        d.SetValue(HandlersProperty, handlers with { DownloadProgress = handlers.DownloadProgress + handler });
    }

    /// <summary>Adds the error handler.</summary>
    /// <param name="d">The UI element that receives animation errors. Other objects are ignored.</param>
    /// <param name="handler">The callback to register for errors.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddErrorHandler(DependencyObject d, AnimationErrorEventHandler handler)
    {
        if (GetHandlers(d) is not { } handlers)
        {
            return;
        }

        d.SetValue(HandlersProperty, handlers with { Error = handlers.Error + handler });
    }

    /// <summary>Adds the loaded handler.</summary>
    /// <param name="d">The UI element that receives the image load event. Other objects are ignored.</param>
    /// <param name="handler">The callback to register for image loading.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddLoadedHandler(DependencyObject d, AnimationLoadedEventHandler handler)
    {
        if (GetHandlers(d) is not { } handlers)
        {
            return;
        }

        d.SetValue(HandlersProperty, handlers with { Loaded = handlers.Loaded + handler });
    }

    /// <summary>Reads the requested duration of one pass through the frames.</summary>
    /// <param name="obj">The object that carries the attached setting.</param>
    /// <returns>The duration, or null to use the delays in the GIF.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static Duration? GetAnimationDuration(DependencyObject obj)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        return (Duration?)obj.GetValue(AnimationDurationProperty);
    }

    /// <summary>Reads the playback speed multiplier.</summary>
    /// <param name="obj">The object that carries the attached setting.</param>
    /// <returns>The multiplier, or null for normal speed.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static double? GetAnimationSpeedRatio(DependencyObject obj)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        return (double?)obj.GetValue(AnimationSpeedRatioProperty);
    }

    /// <summary>Returns the playback controller attached to an image.</summary>
    /// <param name="obj">The object that carries the attached animator.</param>
    /// <returns>The current animator, or null if no animation is attached.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static Animator? GetAnimator(DependencyObject obj)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        return (Animator?)obj.GetValue(AnimatorProperty);
    }

    /// <summary>Reads whether playback starts after the image loads.</summary>
    /// <param name="obj">The object that carries the attached setting.</param>
    /// <returns><c>true</c> to start playback, the default. <c>false</c> shows the first frame.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static bool GetAutoStart(DependencyObject obj)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        return (bool)obj.GetValue(AutoStartProperty);
    }

    /// <summary>Reads whether to decode and hold frame data before playback.</summary>
    /// <param name="element">The object that carries the attached setting.</param>
    /// <returns><c>true</c> to keep frame data in memory. <c>false</c>, the default, decodes frames as needed.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="element"/> is null.</exception>
    public static bool GetCacheFramesInMemory(DependencyObject element)
    {
        ArgumentExceptionHelper.ThrowIfNull(element);

        return (bool)element.GetValue(CacheFramesInMemoryProperty);
    }

    /// <summary>Reads the playback repeat setting.</summary>
    /// <param name="obj">The object that carries the attached setting.</param>
    /// <returns>The requested repeat behavior. The default follows the source GIF's repeat count.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static RepeatBehavior GetRepeatBehavior(DependencyObject obj)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        return (RepeatBehavior)obj.GetValue(RepeatBehaviorProperty);
    }

    /// <summary>Returns the stream chosen as the animation source.</summary>
    /// <param name="obj">The object that carries the attached source.</param>
    /// <returns>The source stream, or null if no stream is set.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static Stream? GetSourceStream(DependencyObject obj)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        return (Stream?)obj.GetValue(SourceStreamProperty);
    }

    /// <summary>Returns the configured image URI before base URI resolution.</summary>
    /// <param name="image">The image that carries the attached source.</param>
    /// <returns>The configured URI, or null if none is set.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="image"/> is null.</exception>
    public static Uri? GetSourceUri(Microsoft.UI.Xaml.Controls.Image image)
    {
        ArgumentExceptionHelper.ThrowIfNull(image);

        return (Uri?)image.GetValue(SourceUriProperty);
    }

    /// <summary>Removes the animation completed handler.</summary>
    /// <param name="d">The UI element that holds the completion callback. Other objects are ignored.</param>
    /// <param name="handler">The completion callback to unregister.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void RemoveAnimationCompletedHandler(DependencyObject d, AnimationCompletedEventHandler handler)
    {
        if (GetHandlers(d) is not { } handlers)
        {
            return;
        }

        var remaining = handlers.Completed;
        remaining -= handler;
        d.SetValue(HandlersProperty, handlers with { Completed = remaining });
    }

    /// <summary>Removes the animation started handler.</summary>
    /// <param name="d">The UI element that holds the start callback. Other objects are ignored.</param>
    /// <param name="handler">The playback start callback to unregister.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void RemoveAnimationStartedHandler(DependencyObject d, AnimationStartedEventHandler handler)
    {
        if (GetHandlers(d) is not { } handlers)
        {
            return;
        }

        var remaining = handlers.Started;
        remaining -= handler;
        d.SetValue(HandlersProperty, handlers with { Started = remaining });
    }

    /// <summary>Removes the download progress handler.</summary>
    /// <param name="d">The UI element that holds the download callback. Other objects are ignored.</param>
    /// <param name="handler">The download progress callback to unregister.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void RemoveDownloadProgressHandler(DependencyObject d, DownloadProgressEventHandler handler)
    {
        if (GetHandlers(d) is not { } handlers)
        {
            return;
        }

        var remaining = handlers.DownloadProgress;
        remaining -= handler;
        d.SetValue(HandlersProperty, handlers with { DownloadProgress = remaining });
    }

    /// <summary>Removes the error handler.</summary>
    /// <param name="d">The UI element that holds the error callback. Other objects are ignored.</param>
    /// <param name="handler">The error callback to unregister.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void RemoveErrorHandler(DependencyObject d, AnimationErrorEventHandler handler)
    {
        if (GetHandlers(d) is not { } handlers)
        {
            return;
        }

        var remaining = handlers.Error;
        remaining -= handler;
        d.SetValue(HandlersProperty, handlers with { Error = remaining });
    }

    /// <summary>Removes the loaded handler.</summary>
    /// <param name="d">The UI element that holds the load callback. Other objects are ignored.</param>
    /// <param name="handler">The image load callback to unregister.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void RemoveLoadedHandler(DependencyObject d, AnimationLoadedEventHandler handler)
    {
        if (GetHandlers(d) is not { } handlers)
        {
            return;
        }

        var remaining = handlers.Loaded;
        remaining -= handler;
        d.SetValue(HandlersProperty, handlers with { Loaded = remaining });
    }

    /// <summary>Sets the duration of one pass through the frames.</summary>
    /// <param name="obj">The object that receives the attached setting.</param>
    /// <param name="value">The duration, or null to use the delays in the GIF.</param>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static void SetAnimationDuration(DependencyObject obj, Duration? value)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        obj.SetValue(AnimationDurationProperty, value);
    }

    /// <summary>Sets the playback speed multiplier.</summary>
    /// <param name="obj">The object that receives the attached setting.</param>
    /// <param name="value">The multiplier, or null for normal speed. Two plays twice as fast.</param>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static void SetAnimationSpeedRatio(DependencyObject obj, double? value)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        obj.SetValue(AnimationSpeedRatioProperty, value);
    }

    /// <summary>Sets the source stream and reloads the image when it changes.</summary>
    /// <param name="obj">The object that receives the attached source.</param>
    /// <param name="value">The image stream. A stream takes precedence over a configured URI.</param>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public static void SetSourceStream(DependencyObject obj, Stream? value)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        obj.SetValue(SourceStreamProperty, value);
    }

    /// <summary>Sets the source address and reloads the image when it changes.</summary>
    /// <param name="image">The image that receives the attached source.</param>
    /// <param name="value">The image address, or null for no source. A source stream takes precedence.</param>
    /// <exception cref="ArgumentNullException"><paramref name="image"/> is null.</exception>
    public static void SetSourceUri(Microsoft.UI.Xaml.Controls.Image image, Uri? value)
    {
        ArgumentExceptionHelper.ThrowIfNull(image);

        image.SetValue(SourceUriProperty, value);
    }
}
