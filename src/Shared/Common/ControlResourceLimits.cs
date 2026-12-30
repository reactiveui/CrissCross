// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Threading;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>
/// How much memory and work the controls accept from content the app did not write. Replace <see cref="Default"/> once
/// at start-up, or set a control's own limits. Every value must be positive; the largest value of its type lifts the
/// limit.
/// </summary>
/// <example><c>ControlResourceLimits.Default = new() { MaximumImagePixels = 80_000_000 };</c></example>
[DebuggerDisplay("ControlResourceLimits: {MaximumImagePixels} image pixels, {MaximumDownloadBytes} download bytes")]
public sealed record ControlResourceLimits
{
    /// <summary>The default most pixels in one picture.</summary>
    private const long DefaultPixels = 16L * 1024 * 1024;

    /// <summary>The default most bytes of one download.</summary>
    private const long DefaultDownload = 32L * 1024 * 1024;

    /// <summary>The default most bytes of decoded frames or cached downloads.</summary>
    private const long DefaultCache = 256L * 1024 * 1024;

    /// <summary>The default most characters in one tag.</summary>
    private const int DefaultTagLength = 2048;

    /// <summary>The default most tags open inside one another.</summary>
    private const int DefaultDepth = 32;

    /// <summary>The default most messages waiting.</summary>
    private const int DefaultQueued = 50;

    /// <summary>The default most saved navigation paths.</summary>
    private const int DefaultHistory = 32;

    /// <summary>The default most ticks on a gauge dial.</summary>
    private const int DefaultGaugeTicks = 10_000;

    /// <summary>The default size of one settings file in bytes.</summary>
    private const long DefaultSettingsFileBytes = 4L * 1024 * 1024;

    /// <summary>The limits of controls that have none of their own.</summary>
    private static ControlResourceLimits _default = new();

    /// <summary>Gets or sets the limits of controls that have none of their own.</summary>
    /// <exception cref="ArgumentNullException">The value is null.</exception>
    public static ControlResourceLimits Default
    {
        get => Volatile.Read(ref _default);
        set
        {
            ArgumentExceptionHelper.ThrowIfNull(value);
            Volatile.Write(ref _default, value);
        }
    }

    /// <summary>Gets the most pixels in an animated image or one of its frames.</summary>
    /// <value>In pixels, 16,777,216 by default. A larger animation is not played and raises its error event.</value>
    /// <exception cref="ArgumentOutOfRangeException">The value is not positive.</exception>
    public long MaximumAnimationPixels
    {
        get;
        init => field = Positive(value);
    } = DefaultPixels;

    /// <summary>Gets the most pixels in a still picture loaded from outside the app.</summary>
    /// <value>In pixels, 16,777,216 by default. A larger picture is not decoded and not shown.</value>
    /// <exception cref="ArgumentOutOfRangeException">The value is not positive.</exception>
    public long MaximumImagePixels
    {
        get;
        init => field = Positive(value);
    } = DefaultPixels;

    /// <summary>Gets the most bytes downloaded for an image tag.</summary>
    /// <value>In bytes, 33,554,432 (32 MB) by default. A larger download stops and the picture is not shown.</value>
    /// <exception cref="ArgumentOutOfRangeException">The value is not positive.</exception>
    public long MaximumImageBytes
    {
        get;
        init => field = Positive(value);
    } = DefaultDownload;

    /// <summary>Gets the most bytes downloaded for an animated image, or the still picture in its place.</summary>
    /// <value>In bytes, 33,554,432 (32 MB) by default. A larger download stops and raises the image's error event.</value>
    /// <exception cref="ArgumentOutOfRangeException">The value is not positive.</exception>
    public long MaximumDownloadBytes
    {
        get;
        init => field = Positive(value);
    } = DefaultDownload;

    /// <summary>Gets the most bytes of decoded frames one animation keeps in memory.</summary>
    /// <value>In bytes, 268,435,456 (256 MB) by default. A larger animation decodes each frame as it is shown.</value>
    /// <exception cref="ArgumentOutOfRangeException">The value is not positive.</exception>
    public long MaximumFrameCacheBytes
    {
        get;
        init => field = Positive(value);
    } = DefaultCache;

    /// <summary>Gets the most bytes of downloaded images kept in the download cache folder.</summary>
    /// <value>In bytes, 268,435,456 (256 MB) by default. The oldest cached downloads are deleted to stay within it.</value>
    /// <exception cref="ArgumentOutOfRangeException">The value is not positive.</exception>
    public long MaximumDownloadCacheBytes
    {
        get;
        init => field = Positive(value);
    } = DefaultCache;

    /// <summary>Gets the most characters in a BBCode tag, brackets included.</summary>
    /// <value>In characters, 2,048 by default. A longer tag is shown as text.</value>
    /// <exception cref="ArgumentOutOfRangeException">The value is not positive.</exception>
    public int MaximumTagLength
    {
        get;
        init => field = Positive(value);
    } = DefaultTagLength;

    /// <summary>Gets the most BBCode tags open inside one another.</summary>
    /// <value>
    /// In tags, 32 by default. A deeper tag is shown as text. WPF lays nested text out by recursion, so a value much
    /// higher than the default can overflow the stack in WPF's own layout, which ends the process.
    /// </value>
    /// <exception cref="ArgumentOutOfRangeException">The value is not positive.</exception>
    public int MaximumNestingDepth
    {
        get;
        init => field = Positive(value);
    } = DefaultDepth;

    /// <summary>Gets the most snackbars waiting to be shown.</summary>
    /// <value>In messages, 50 by default. The oldest waiting one is dropped to make room.</value>
    /// <exception cref="ArgumentOutOfRangeException">The value is not positive.</exception>
    public int MaximumQueuedMessages
    {
        get;
        init => field = Positive(value);
    } = DefaultQueued;

    /// <summary>Gets the most journal entries a navigation view keeps, and breadcrumb paths it saves per destination.</summary>
    /// <value>
    /// In entries or paths, 32 by default. The oldest is dropped to make room, so going back stops at the oldest one
    /// kept.
    /// </value>
    /// <exception cref="ArgumentOutOfRangeException">The value is not positive.</exception>
    public int MaximumNavigationHistory
    {
        get;
        init => field = Positive(value);
    } = DefaultHistory;

    /// <summary>Gets the most tick marks a circular gauge draws on its dial.</summary>
    /// <value>In major and minor ticks together, 10,000 by default. The rest of the dial is left without ticks.</value>
    /// <exception cref="ArgumentOutOfRangeException">The value is not positive.</exception>
    public int MaximumGaugeTicks
    {
        get;
        init => field = Positive(value);
    } = DefaultGaugeTicks;

    /// <summary>Gets the most bytes of one settings file that <c>JsonFileStore</c> reads or writes.</summary>
    /// <value>
    /// In bytes, 4,194,304 (4 MB) by default. Settings that would make a larger file are not saved, and the file stays
    /// as it was. A file that is already larger is not read, the same as a damaged file: the object keeps its defaults,
    /// and the next save replaces the old file. To keep what it holds, copy the file or raise the limit before then.
    /// </value>
    /// <exception cref="ArgumentOutOfRangeException">The value is not positive.</exception>
    public long MaximumSettingsFileBytes
    {
        get;
        init => field = Positive(value);
    } = DefaultSettingsFileBytes;

    /// <summary>Checks that a size limit is positive.</summary>
    /// <param name="value">The size in bytes or pixels.</param>
    /// <returns>The same size.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The size is zero or negative.</exception>
    private static long Positive(long value)
    {
        ArgumentOutOfRangeExceptionHelper.ThrowIfNegativeOrZero(value);
        return value;
    }

    /// <summary>Checks that a count or length limit is positive.</summary>
    /// <param name="value">The count or length.</param>
    /// <returns>The same count or length.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The count or length is zero or negative.</exception>
    private static int Positive(int value)
    {
        ArgumentOutOfRangeExceptionHelper.ThrowIfNegativeOrZero(value);
        return value;
    }
}
